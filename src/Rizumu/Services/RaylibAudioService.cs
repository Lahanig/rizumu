using Raylib_cs;

namespace Rizumu.Services;

public class RaylibAudioService
{
    private readonly SettingsService _settingsService;

    private Music? _currentMusic;
    private float _volume = 0.1f;
    private string _lastFilePath = "Unknown";
    private bool _isPaused = false;
    private readonly CancellationTokenSource _cts = new();
    private readonly object _lock = new();

    // public event Action<float, float>? OnProgressChanged;
    public event Action? OnTrackFinished;

    public RaylibAudioService(SettingsService settingsService)
    {
        Raylib.InitAudioDevice();

        _settingsService = settingsService;

        _volume = _settingsService.GetSettingsPropertyByName<int>("CurrentVolume") / 100f;

        Task.Run(AudioLoop, _cts.Token);
    }

    private async Task AudioLoop()
    {
        while (!_cts.Token.IsCancellationRequested)
        {
            lock (_lock)
            {
                if (_currentMusic.HasValue)
                {
                    Music music = _currentMusic.Value;

                    Raylib.UpdateMusicStream(music);

                    float currentTime = GetCurrentSeconds();
                    float totalTime = GetTotalSeconds();

                    // OnProgressChanged?.Invoke(currentTime, totalTime);

                    // Console.WriteLine($"{currentTime} {totalTime} {totalTime > 0}");
                    if (totalTime > 0 && currentTime >= (totalTime - 0.1f))
                    {
                        // Stop();

                        // if (_settingsService.GetSettingsPropertyByName<bool>("LoopTrackOnFinish"))
                        //     LoadAndPlay(_lastFilePath);
                        // else
                        Load(_lastFilePath);

                        OnTrackFinished?.Invoke();

                        // GLib.Functions.IdleAdd(
                        //     0,
                        //     () =>
                        //     {
                        //         OnTrackFinished?.Invoke();
                        //         return false;
                        //     }
                        // );
                    }
                    else
                    {
                        Raylib.UpdateMusicStream(music);
                    }
                }
            }

            await Task.Delay(16);
        }
    }

    public string GetLastTrackPath()
    {
        return _lastFilePath;
    }

    public void PlayLastTrack()
    {
        if (!File.Exists(_lastFilePath))
            throw new FileNotFoundException("Audio file not found", _lastFilePath);

        lock (_lock)
        {
            Stop();

            _currentMusic = Raylib.LoadMusicStream(_lastFilePath);
            Raylib.SetMusicVolume(_currentMusic.Value, _volume);
            Raylib.PlayMusicStream(_currentMusic.Value);
            _isPaused = false;
        }
    }

    public float GetCurrentSeconds()
    {
        lock (_lock)
        {
            return _currentMusic.HasValue ? Raylib.GetMusicTimePlayed(_currentMusic.Value) : 0.0f;
        }
    }

    public float GetTotalSeconds()
    {
        lock (_lock)
        {
            return _currentMusic.HasValue ? Raylib.GetMusicTimeLength(_currentMusic.Value) : 0.0f;
        }
    }

    public void LoadAndPlay(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Audio file not found", filePath);

        lock (_lock)
        {
            Stop();

            _currentMusic = Raylib.LoadMusicStream(filePath);
            Raylib.SetMusicVolume(_currentMusic.Value, _volume);
            Raylib.PlayMusicStream(_currentMusic.Value);
            _isPaused = false;

            _lastFilePath = filePath;
        }
    }

    public void Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Audio file not found", filePath);

        lock (_lock)
        {
            Stop();

            _currentMusic = Raylib.LoadMusicStream(filePath);
            Raylib.SetMusicVolume(_currentMusic.Value, _volume);
            Raylib.PlayMusicStream(_currentMusic.Value);
            Raylib.PauseMusicStream(_currentMusic.Value);
            _isPaused = true;

            _lastFilePath = filePath;
        }
    }

    public void TogglePause()
    {
        lock (_lock)
        {
            if (!_currentMusic.HasValue)
                return;

            _isPaused = !_isPaused;

            if (_isPaused)
                Raylib.PauseMusicStream(_currentMusic.Value);
            else
                Raylib.ResumeMusicStream(_currentMusic.Value);
        }
    }

    public void PlayMusicStream()
    {
        lock (_lock)
        {
            if (!_currentMusic.HasValue)
                return;

            _isPaused = false;

            Raylib.ResumeMusicStream(_currentMusic.Value);
        }
    }

    public void PauseMusicStream()
    {
        lock (_lock)
        {
            if (!_currentMusic.HasValue)
                return;

            _isPaused = true;

            Raylib.PauseMusicStream(_currentMusic.Value);
        }
    }

    public void SetVolume(float volume)
    {
        lock (_lock)
        {
            _volume = Math.Clamp(volume, 0.0f, 1.0f);

            if (_currentMusic.HasValue)
            {
                Raylib.SetMusicVolume(_currentMusic.Value, _volume);
            }
        }
    }

    public void Seek(float positionInSeconds)
    {
        lock (_lock)
        {
            if (_currentMusic.HasValue)
            {
                // Raylib.PauseMusicStream(_currentMusic.Value);

                Raylib.SeekMusicStream(_currentMusic.Value, positionInSeconds);

                // Raylib.UpdateMusicStream(_currentMusic.Value);
                //
                // Raylib.ResumeMusicStream(_currentMusic.Value);
            }
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            if (!_currentMusic.HasValue)
                return;

            Raylib.StopMusicStream(_currentMusic.Value);
            Raylib.UnloadMusicStream(_currentMusic.Value);
            _currentMusic = null;
            _isPaused = false;
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        Stop();
        Raylib.CloseAudioDevice();
        _cts.Dispose();
    }
}
