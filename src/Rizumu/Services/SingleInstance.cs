using System.Collections.Concurrent;
using System.IO.Pipes;
using System.Text;

namespace Rizumu.Services;

/// <summary>
/// Keeps the player to one window per session and hands the file of a second
/// launch to the instance that is already running.
///
/// GIO has exactly this built in - <c>HandlesOpen</c> plus the single instance
/// flag - but its Windows implementation reaches the other instance through a
/// D-Bus session bus, and Windows has no session bus. Without a bus the second
/// double click starts a second player, two windows fight over the SMTC session
/// and the file the user clicked is played by whichever one wins.
///
/// A named mutex answers "is one already running" and a named pipe carries the
/// path across, which needs no daemon and no extra dependency.
/// </summary>
public sealed class SingleInstance : IDisposable
{
    private const string MutexName = @"Local\Rizumu.SingleInstance";
    private const string PipeName = "Rizumu.OpenFile";

    /// <summary>How long a second launch keeps trying to reach the first one.</summary>
    private const int ForwardTimeoutMs = 5000;

    private readonly Mutex _mutex;
    private readonly bool _ownsMutex;
    private readonly CancellationTokenSource _stop = new();

    private Thread? _listenerThread;

    /// <summary>Paths received from later launches, to be played by the UI thread.</summary>
    public ConcurrentQueue<string> Incoming { get; } = new();

    /// <summary>True when this process is the one that owns the player window.</summary>
    public bool IsFirstInstance => _ownsMutex;

    private SingleInstance(Mutex mutex, bool ownsMutex)
    {
        _mutex = mutex;
        _ownsMutex = ownsMutex;
    }

    public static SingleInstance Acquire()
    {
        var mutex = new Mutex(initiallyOwned: false, MutexName);

        bool ownsMutex;

        try
        {
            // A mutex left behind by a crashed player is reported as abandoned:
            // nobody is listening, so this process takes over.
            ownsMutex = mutex.WaitOne(0);
        }
        catch (AbandonedMutexException)
        {
            ownsMutex = true;
        }

        return new SingleInstance(mutex, ownsMutex);
    }

    /// <summary>
    /// Starts the pipe server that receives paths from later launches. Only the
    /// first instance calls this; incoming paths land in <see cref="Incoming"/>.
    /// </summary>
    public void StartListening()
    {
        if (!_ownsMutex || _listenerThread is not null)
            return;

        _listenerThread = new Thread(ListenLoop)
        {
            IsBackground = true,
            Name = "Rizumu single instance",
        };

        _listenerThread.Start();
    }

    /// <summary>
    /// Sends the paths to the running player. Returns false when it could not be
    /// reached, in which case the caller is better off starting normally.
    /// </summary>
    public bool Forward(IEnumerable<string> files)
    {
        string[] paths = files.Where(path => !string.IsNullOrWhiteSpace(path)).ToArray();

        if (paths.Length == 0)
            return true;

        long deadline = Environment.TickCount64 + ForwardTimeoutMs;

        while (Environment.TickCount64 < deadline)
        {
            try
            {
                using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);

                // The player may still be starting, so keep retrying until the
                // deadline instead of failing on the first refused connection.
                client.Connect(500);

                using var writer = new StreamWriter(client, new UTF8Encoding(false))
                {
                    AutoFlush = true,
                };

                foreach (string path in paths)
                    writer.WriteLine(path);

                return true;
            }
            catch (Exception)
            {
                Thread.Sleep(150);
            }
        }

        return false;
    }

    private void ListenLoop()
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                using var server = new NamedPipeServerStream(
                    PipeName,
                    PipeDirection.In,
                    1,
                    PipeTransmissionMode.Byte,
                    PipeOptions.None
                );

                server.WaitForConnection();

                using var reader = new StreamReader(server, Encoding.UTF8);

                string? line;

                while ((line = reader.ReadLine()) is not null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        Incoming.Enqueue(line);
                }
            }
            catch (Exception)
            {
                // The pipe went away (shutdown, or a client that vanished halfway
                // through). Recreate it and keep waiting.
                if (_stop.IsCancellationRequested)
                    break;

                Thread.Sleep(100);
            }
        }
    }

    public void Dispose()
    {
        _stop.Cancel();

        if (_ownsMutex)
        {
            try
            {
                _mutex.ReleaseMutex();
            }
            catch (ApplicationException)
            {
                // Not the owner any more - nothing to release.
            }
        }

        _mutex.Dispose();
        _stop.Dispose();
    }
}
