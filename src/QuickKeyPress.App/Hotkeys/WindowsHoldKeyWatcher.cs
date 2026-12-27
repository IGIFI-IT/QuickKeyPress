using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace QuickKeyPress.App.Hotkeys;

/// <summary>
/// Watches Ctrl on Windows with a low-level keyboard hook (WH_KEYBOARD_LL). The hook only observes;
/// it never blocks the key, so Ctrl keeps working normally in the application the user is in.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsHoldKeyWatcher : IHoldKeyWatcher
{
    private const int WhKeyboardLl = 13;
    private const int VkControl = 0x11;
    private const int VkLControl = 0xA2;
    private const int VkRControl = 0xA3;
    private const int WmKeyDown = 0x0100;
    private const int WmKeyUp = 0x0101;
    private const int WmSysKeyDown = 0x0104;
    private const int WmSysKeyUp = 0x0105;

    private readonly LowLevelKeyboardProc _callback;
    private IntPtr _hook;

    public WindowsHoldKeyWatcher()
    {
        // The delegate must be kept alive for as long as the hook is installed.
        _callback = HookCallback;
    }

    public bool IsSupported => true;

    public string Description => "Windows low-level keyboard hook";

    public event EventHandler<bool>? CtrlStateChanged;

    public void Start()
    {
        if (_hook != IntPtr.Zero)
        {
            return;
        }

        using var process = Process.GetCurrentProcess();
        using var module = process.MainModule;
        var handle = GetModuleHandle(module?.ModuleName);

        _hook = SetWindowsHookEx(WhKeyboardLl, _callback, handle, 0);
        if (_hook == IntPtr.Zero)
        {
            throw new InvalidOperationException($"Could not install the keyboard hook (error {Marshal.GetLastWin32Error()}).");
        }
    }

    public void Stop()
    {
        if (_hook == IntPtr.Zero)
        {
            return;
        }

        UnhookWindowsHookEx(_hook);
        _hook = IntPtr.Zero;
    }

    public void Dispose() => Stop();

    private IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0)
        {
            var message = wParam.ToInt32();
            if (message is WmKeyDown or WmKeyUp or WmSysKeyDown or WmSysKeyUp)
            {
                var info = Marshal.PtrToStructure<KbdLlHookStruct>(lParam);
                if (info.VkCode is VkControl or VkLControl or VkRControl)
                {
                    var isDown = message is WmKeyDown or WmSysKeyDown;
                    CtrlStateChanged?.Invoke(this, isDown);
                }
            }
        }

        return CallNextHookEx(_hook, code, wParam, lParam);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KbdLlHookStruct
    {
        public int VkCode;
        public int ScanCode;
        public int Flags;
        public int Time;
        public IntPtr ExtraInfo;
    }

    private delegate IntPtr LowLevelKeyboardProc(int code, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc callback, IntPtr module, uint threadId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hook);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? moduleName);
}
