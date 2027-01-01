using System.Runtime.InteropServices;
using Gio;
using GLib;
using Rizumu.Interfaces;

namespace Rizumu.Services;

public class MprisService : IMediaService
{
    private const string IntrospectionXml = """
        <node>
          <interface name="org.mpris.MediaPlayer2">
            <method name="Raise"/>
            <method name="Quit"/>
            <property name="CanQuit" type="b" access="read"/>
            <property name="CanRaise" type="b" access="read"/>
            <property name="HasTrackList" type="b" access="read"/>
            
            <property name="Identity" type="s" access="read"/>
            <property name="DesktopEntry" type="s" access="read"/>
            <property name="SupportedUriSchemes" type="as" access="read"/>
            <property name="SupportedMimeTypes" type="as" access="read"/>
          </interface>
          <interface name="org.mpris.MediaPlayer2.Player">
            <method name="Next"/>
            <method name="Previous"/>
            <method name="Pause"/>
            <method name="PlayPause"/>
            <method name="Stop"/>
            <method name="Play"/>
            
            <method name="Seek">
              <arg direction="in" name="Offset" type="x"/>
            </method>
            <method name="SetPosition">
              <arg direction="in" name="TrackId" type="o"/>
              <arg direction="in" name="Position" type="x"/>
            </method>
            <method name="OpenUri">
              <arg direction="in" name="Uri" type="s"/>
            </method>
            <signal name="Seeked">
              <arg name="Position" type="x"/>
            </signal>
            <property name="PlaybackStatus" type="s" access="read"/>
            <property name="Rate" type="d" access="readwrite"/>
            <property name="Metadata" type="a{sv}" access="read"/>
            <property name="Volume" type="d" access="readwrite"/>
            <property name="Position" type="x" access="read"/>
            <property name="MinimumRate" type="d" access="read"/>
            <property name="MaximumRate" type="d" access="read"/>
            <property name="CanGoNext" type="b" access="read"/>
            <property name="CanGoPrevious" type="b" access="read"/>
            <property name="CanPlay" type="b" access="read"/>
            <property name="CanPause" type="b" access="read"/>
            <property name="CanSeek" type="b" access="read"/>
            <property name="CanControl" type="b" access="read"/> 
            <property name="Shuffle" type="b" access="readwrite"/>
          </interface>
        </node>
        """;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void NativeMethodCallFunc(
        IntPtr connection,
        IntPtr sender,
        IntPtr objectPath,
        IntPtr interfaceName,
        IntPtr methodName,
        IntPtr parameters,
        IntPtr invocation,
        IntPtr userData
    );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr NativeGetPropertyFunc(
        IntPtr connection,
        IntPtr sender,
        IntPtr objectPath,
        IntPtr interfaceName,
        IntPtr propertyName,
        IntPtr error,
        IntPtr userData
    );

    [StructLayout(LayoutKind.Sequential)]
    private struct GDBusInterfaceVTable
    {
        public IntPtr MethodCall;
        public IntPtr GetProperty;
        public IntPtr SetProperty;
        public IntPtr Padding1;
        public IntPtr Padding2;
        public IntPtr Padding3;
        public IntPtr Padding4;
        public IntPtr Padding5;
        public IntPtr Padding6;
        public IntPtr Padding7;
        public IntPtr Padding8;
    }

    [DllImport("libglib-2.0.so.0")]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool g_variant_get_boolean(IntPtr value);

    [DllImport("libgio-2.0.so.0")]
    private static extern uint g_dbus_connection_register_object(
        IntPtr connection,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string objectPath,
        IntPtr interfaceInfo,
        ref GDBusInterfaceVTable vtable,
        IntPtr userData,
        IntPtr userDataFreeFunc,
        out IntPtr error
    );

    [DllImport("libgio-2.0.so.0")]
    private static extern void g_dbus_method_invocation_return_value(
        IntPtr invocation,
        IntPtr parameters
    );

    [DllImport("libglib-2.0.so.0")]
    private static extern IntPtr g_variant_ref(IntPtr variant);

    private readonly Gtk.Application _app;
    private Gtk.Window? _window;
    private DBusConnection? _connection;
    private uint _ownerId;

    private readonly NativeMethodCallFunc _methodCallDelegate;
    private readonly NativeGetPropertyFunc _getPropertyDelegate;
    private GDBusInterfaceVTable _vtable;

    private string _playbackStatus = "Stopped";
    private string _title = "";
    private string _artist = "";
    private string _artUrl = "";

    public event System.Action? PlayPauseRequested;
    public event System.Action? PlayRequested;
    public event System.Action? PauseRequested;
    public event System.Action? StopRequested;
    public event System.Action? NextRequested;
    public event System.Action? PreviousRequested;
    public event Action<long>? SeekRequested;
    public event Action<long>? SetPositionRequested;

    private long _lengthMicroseconds;
    private long _positionMicroseconds;

    private Func<double>? _positionProvider;

    private readonly NativeSetPropertyFunc _setPropertyDelegate;
    private Func<double>? _volumeProvider; // 0.0 .. 1.0
    public event Action<double>? VolumeChangeRequested; // 0.0 .. 1.0

    private Func<bool>? _shuffleProvider;
    public event Action<bool>? ShuffleChangeRequested;

    [DllImport("libglib-2.0.so.0")]
    private static extern void g_variant_get(
        IntPtr value,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string formatString,
        out long arg1
    );

    [DllImport("libglib-2.0.so.0")]
    private static extern void g_variant_get(
        IntPtr value,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string formatString,
        out IntPtr trackId,
        out long position
    );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate bool NativeSetPropertyFunc(
        IntPtr connection,
        IntPtr sender,
        IntPtr objectPath,
        IntPtr interfaceName,
        IntPtr propertyName,
        IntPtr value,
        IntPtr error,
        IntPtr userData
    );

    [DllImport("libglib-2.0.so.0")]
    private static extern double g_variant_get_double(IntPtr value);

    public MprisService(Gtk.Application app)
    {
        _app = app;
        _methodCallDelegate = OnNativeMethodCall;
        _getPropertyDelegate = OnNativeGetProperty;
        _setPropertyDelegate = OnNativeSetProperty;

        _vtable = new GDBusInterfaceVTable
        {
            MethodCall = Marshal.GetFunctionPointerForDelegate(_methodCallDelegate),
            GetProperty = Marshal.GetFunctionPointerForDelegate(_getPropertyDelegate),
            SetProperty = Marshal.GetFunctionPointerForDelegate(_setPropertyDelegate),
        };
    }

    public void SetShuffleProvider(Func<bool> shuffleProvider)
    {
        _shuffleProvider = shuffleProvider;
    }

    public void NotifyShuffleChanged(bool isShuffle)
    {
        EmitPropertyChanged("Shuffle", Variant.NewBoolean(isShuffle));
    }

    public void SetPositionProvider(Func<double> positionProvider)
    {
        _positionProvider = positionProvider;
    }

    public void SetWindow(Gtk.Window window) => _window = window;

    public void SetVolumeProvider(Func<double> volumeProvider)
    {
        _volumeProvider = volumeProvider;
    }

    public void NotifyVolumeChanged(double normalizedVolume)
    {
        double clamped = Math.Clamp(normalizedVolume, 0.0, 1.0);
        EmitPropertyChanged("Volume", Variant.NewDouble(clamped));
    }

    public void Register()
    {
        if (!OperatingSystem.IsLinux())
        {
            Console.WriteLine("[MPRIS] Skipped: MPRIS is only supported on Linux.");
            return;
        }

        _connection = _app.GetDbusConnection();
        if (_connection is null)
        {
            Console.WriteLine("[MPRIS] Error: Gtk.Application D-Bus connection is null!");
            return;
        }

        var nodeInfo = DBusNodeInfo.NewForXml(IntrospectionXml);
        var rootIface = nodeInfo.LookupInterface("org.mpris.MediaPlayer2")!;
        var playerIface = nodeInfo.LookupInterface("org.mpris.MediaPlayer2.Player")!;

        g_dbus_connection_register_object(
            _connection.Handle.DangerousGetHandle(),
            "/org/mpris/MediaPlayer2",
            rootIface.Handle.DangerousGetHandle(),
            ref _vtable,
            IntPtr.Zero,
            IntPtr.Zero,
            out _
        );

        g_dbus_connection_register_object(
            _connection.Handle.DangerousGetHandle(),
            "/org/mpris/MediaPlayer2",
            playerIface.Handle.DangerousGetHandle(),
            ref _vtable,
            IntPtr.Zero,
            IntPtr.Zero,
            out _
        );

        _ownerId = Gio.Functions.BusOwnNameOnConnection(
            _connection,
            "org.mpris.MediaPlayer2.rizumu",
            BusNameOwnerFlags.None,
            null,
            null
        );

        Console.WriteLine("[MPRIS] Native Gio.DBus registered successfully!");
    }

    private bool OnNativeSetProperty(
        IntPtr connection,
        IntPtr sender,
        IntPtr objectPath,
        IntPtr interfaceName,
        IntPtr propertyNamePtr,
        IntPtr valuePtr,
        IntPtr error,
        IntPtr userData
    )
    {
        string propertyName = Marshal.PtrToStringUTF8(propertyNamePtr) ?? "";

        if (propertyName == "Volume" && valuePtr != IntPtr.Zero)
        {
            double newVolume = Math.Clamp(g_variant_get_double(valuePtr), 0.0, 1.0);
            VolumeChangeRequested?.Invoke(newVolume);
            return true;
        }

        if (propertyName == "Shuffle" && valuePtr != IntPtr.Zero)
        {
            bool newShuffle = g_variant_get_boolean(valuePtr);
            ShuffleChangeRequested?.Invoke(newShuffle);
            return true;
        }

        return false;
    }

    private void OnNativeMethodCall(
        IntPtr connection,
        IntPtr sender,
        IntPtr objectPath,
        IntPtr interfaceName,
        IntPtr methodNamePtr,
        IntPtr parameters,
        IntPtr invocation,
        IntPtr userData
    )
    {
        string methodName = Marshal.PtrToStringUTF8(methodNamePtr) ?? "";

        switch (methodName)
        {
            case "Raise":
                (_app.ActiveWindow ?? _window)?.Present();
                break;
            case "Quit":
                _app.Quit();
                break;
            case "PlayPause":
                PlayPauseRequested?.Invoke();
                break;
            case "Play":
                PlayRequested?.Invoke();
                break;
            case "Pause":
                PauseRequested?.Invoke();
                break;
            case "Stop":
                StopRequested?.Invoke();
                break;
            case "Next":
                NextRequested?.Invoke();
                break;
            case "Previous":
                PreviousRequested?.Invoke();
                break;
            case "Seek":
                if (parameters != IntPtr.Zero)
                {
                    g_variant_get(parameters, "(x)", out long offset);
                    SeekRequested?.Invoke(offset);
                }
                break;
            case "SetPosition":
                if (parameters != IntPtr.Zero)
                {
                    g_variant_get(parameters, "(ox)", out _, out long position);
                    SetPositionRequested?.Invoke(position);
                }
                break;
        }

        g_dbus_method_invocation_return_value(invocation, IntPtr.Zero);
    }

    private IntPtr OnNativeGetProperty(
        IntPtr connection,
        IntPtr sender,
        IntPtr objectPath,
        IntPtr interfaceName,
        IntPtr propertyNamePtr,
        IntPtr error,
        IntPtr userData
    )
    {
        string propertyName = Marshal.PtrToStringUTF8(propertyNamePtr) ?? "";

        Variant? result = propertyName switch
        {
            "CanQuit" or "CanRaise" => Variant.NewBoolean(true),
            "HasTrackList" => Variant.NewBoolean(false),
            "Identity" => Variant.NewString("Rizumu"),
            "DesktopEntry" => Variant.NewString("org.lahanig.rizumu"),
            "SupportedUriSchemes" => Variant.NewStrv(["file", "http", "https"]),
            "SupportedMimeTypes" => Variant.NewStrv(["audio/mpeg", "audio/flac", "audio/ogg"]),

            "Shuffle" => Variant.NewBoolean(_shuffleProvider?.Invoke() ?? false),
            "PlaybackStatus" => Variant.NewString(_playbackStatus),
            "Volume" => Variant.NewDouble(Math.Clamp(_volumeProvider?.Invoke() ?? 1.0, 0.0, 1.0)),
            "Rate" or "MinimumRate" or "MaximumRate" => Variant.NewDouble(1.0),
            "Position" => Variant.NewInt64(
                (long)((_positionProvider?.Invoke() ?? 0.0) * 1_000_000)
            ),
            "CanGoNext"
            or "CanGoPrevious"
            or "CanPlay"
            or "CanPause"
            or "CanSeek"
            or "CanControl" => Variant.NewBoolean(true),
            "Metadata" => BuildMetadataVariant(),
            _ => null,
        };

        return result is null ? IntPtr.Zero : g_variant_ref(result.Handle.DangerousGetHandle());
    }

    private Variant BuildMetadataVariant()
    {
        var builder = VariantBuilder.New(VariantType.New("a{sv}"));

        builder.AddValue(
            Variant.NewDictEntry(
                Variant.NewString("mpris:trackid"),
                Variant.NewVariant(Variant.NewObjectPath("/org/mpris/MediaPlayer2/Track/1"))
            )
        );

        if (!string.IsNullOrEmpty(_title))
        {
            builder.AddValue(
                Variant.NewDictEntry(
                    Variant.NewString("xesam:title"),
                    Variant.NewVariant(Variant.NewString(_title))
                )
            );
        }

        if (!string.IsNullOrEmpty(_artist))
        {
            builder.AddValue(
                Variant.NewDictEntry(
                    Variant.NewString("xesam:artist"),
                    Variant.NewVariant(Variant.NewStrv([_artist]))
                )
            );
        }

        if (!string.IsNullOrEmpty(_artUrl))
        {
            builder.AddValue(
                Variant.NewDictEntry(
                    Variant.NewString("mpris:artUrl"),
                    Variant.NewVariant(Variant.NewString(_artUrl))
                )
            );
        }

        if (_lengthMicroseconds > 0)
        {
            builder.AddValue(
                Variant.NewDictEntry(
                    Variant.NewString("mpris:length"),
                    Variant.NewVariant(Variant.NewInt64(_lengthMicroseconds))
                )
            );
        }

        return builder.End();
    }

    public void UpdatePlaybackStatus(string status)
    {
        _playbackStatus = status;
        EmitPropertyChanged("PlaybackStatus", Variant.NewString(status));
    }

    public void UpdateMetadata(
        string title,
        string artist,
        double durationSeconds,
        string artUrl = ""
    )
    {
        _title = title;
        _artist = artist;
        _artUrl = artUrl;
        _lengthMicroseconds = (long)(durationSeconds * 1_000_000);
        _positionMicroseconds = 0;

        EmitPropertyChanged("Metadata", BuildMetadataVariant());
    }

    public void UpdatePosition(double currentSeconds)
    {
        _positionMicroseconds = (long)(currentSeconds * 1_000_000);
    }

    public void NotifySeeked(double newSeconds)
    {
        _positionMicroseconds = (long)(newSeconds * 1_000_000);
        if (_connection is null)
            return;

        var signalParams = Variant.NewTuple([Variant.NewInt64(_positionMicroseconds)]);

        _connection.EmitSignal(
            null,
            "/org/mpris/MediaPlayer2",
            "org.mpris.MediaPlayer2.Player",
            "Seeked",
            signalParams
        );
    }

    private void EmitPropertyChanged(string propName, Variant value)
    {
        if (_connection is null)
            return;
        var changedProps = VariantBuilder.New(VariantType.New("a{sv}"));
        changedProps.AddValue(
            Variant.NewDictEntry(Variant.NewString(propName), Variant.NewVariant(value))
        );
        var signalParams = Variant.NewTuple([
            Variant.NewString("org.mpris.MediaPlayer2.Player"),
            changedProps.End(),
            Variant.NewStrv([]),
        ]);
        _connection.EmitSignal(
            null,
            "/org/mpris/MediaPlayer2",
            "org.freedesktop.DBus.Properties",
            "PropertiesChanged",
            signalParams
        );
    }
}
