using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace QuickKeyPress.App.Hotkeys;

/// <summary>
/// Watches Ctrl on X11 by asking the X server for the current keyboard state a few times a second
/// (XQueryKeymap). It reads state only, so it never grabs the keyboard from the focused application.
/// </summary>
[SupportedOSPlatform("linux")]
public sealed class X11HoldKeyWatcher : IHoldKeyWatcher
{
    private const int ControlLeft = 0xFFE3;
    private const int ControlRight = 0xFFE4;
    private const int KeymapBytes = 32;

    private readonly object _gate = new();
    private readonly byte[] _keymap = new byte[KeymapBytes];
    private Timer? _timer;
    private IntPtr _display;
    private int _leftKeycode;
    private int _rightKeycode;
    private bool _isDown;

    public bool IsSupported => true;

    public string Description => "X11 keyboard state polling (XQueryKeymap)";

    public event EventHandler<bool>? CtrlStateChanged;

    public void Start()
    {
        if (_display != IntPtr.Zero)
        {
            return;
        }

        _display = XOpenDisplay(IntPtr.Zero);
        if (_display == IntPtr.Zero)
        {
            throw new InvalidOperationException("Could not open the X display.");
        }

        _leftKeycode = XKeysymToKeycode(_display, (IntPtr)ControlLeft);
        _rightKeycode = XKeysymToKeycode(_display, (IntPtr)ControlRight);
        _timer = new Timer(Poll, null, 0, 40);
    }

    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;

        if (_display != IntPtr.Zero)
        {
            XCloseDisplay(_display);
            _display = IntPtr.Zero;
        }
    }

    public void Dispose() => Stop();

    private void Poll(object? state)
    {
        lock (_gate)
        {
            if (_display == IntPtr.Zero)
            {
                return;
            }

            XQueryKeymap(_display, _keymap);
            var isDown = IsPressed(_leftKeycode) || IsPressed(_rightKeycode);
            if (isDown == _isDown)
            {
                return;
            }

            _isDown = isDown;
            CtrlStateChanged?.Invoke(this, isDown);
        }
    }

    private bool IsPressed(int keycode)
    {
        if (keycode <= 0)
        {
            return false;
        }

        var index = keycode / 8;
        if (index >= _keymap.Length)
        {
            return false;
        }

        return (_keymap[index] & (1 << (keycode % 8))) != 0;
    }

    [DllImport("libX11.so.6")]
    private static extern IntPtr XOpenDisplay(IntPtr displayName);

    [DllImport("libX11.so.6")]
    private static extern int XCloseDisplay(IntPtr display);

    [DllImport("libX11.so.6")]
    private static extern int XKeysymToKeycode(IntPtr display, IntPtr keySym);

    [DllImport("libX11.so.6")]
    private static extern int XQueryKeymap(IntPtr display, byte[] keys);
}
