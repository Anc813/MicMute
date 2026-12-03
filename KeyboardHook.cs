using Shortcut;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MicMute
{
    /// <summary>
    /// Low-level keyboard hook for one hotkey. Unlike RegisterHotKey it reports
    /// both press and release, which push-to-talk needs.
    /// The matching key is swallowed, so other apps (and the shell, e.g. the
    /// Mail key opening a mail client) do not see it.
    /// Must be started from a thread with a message loop (the UI thread).
    /// </summary>
    public sealed class KeyboardHook : IDisposable
    {
        public event Action KeyDown;
        public event Action KeyUp;

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;

        private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        // Keep a reference so the GC does not collect the delegate while Windows uses it.
        private readonly HookProc proc;
        private IntPtr hookHandle = IntPtr.Zero;
        private Hotkey hotkey;
        private bool isDown;

        public KeyboardHook()
        {
            proc = HookCallback;
        }

        public bool IsActive => hookHandle != IntPtr.Zero;

        public void Start(Hotkey key)
        {
            Stop();
            hotkey = key;
            using (var module = Process.GetCurrentProcess().MainModule)
            {
                hookHandle = SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(module.ModuleName), 0);
            }
            if (hookHandle == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        public void Stop()
        {
            if (hookHandle != IntPtr.Zero)
            {
                UnhookWindowsHookEx(hookHandle);
                hookHandle = IntPtr.Zero;
            }
            if (isDown)
            {
                // Hook removed while the key is held: report release so the caller can restore state.
                isDown = false;
                KeyUp?.Invoke();
            }
            hotkey = null;
        }

        private static bool Pressed(Keys key) => (GetAsyncKeyState((int)key) & 0x8000) != 0;

        private bool ModifiersMatch()
        {
            Modifiers m = Modifiers.None;
            if (Pressed(Keys.ControlKey)) m |= Modifiers.Control;
            if (Pressed(Keys.Menu)) m |= Modifiers.Alt;
            if (Pressed(Keys.ShiftKey)) m |= Modifiers.Shift;
            if (Pressed(Keys.LWin) || Pressed(Keys.RWin)) m |= Modifiers.Win;
            return m == hotkey.Modifier;
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && hotkey != null)
            {
                var data = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                if ((Keys)data.vkCode == hotkey.Key)
                {
                    int msg = wParam.ToInt32();
                    if (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN)
                    {
                        if (isDown) return (IntPtr)1; // auto-repeat
                        if (ModifiersMatch())
                        {
                            isDown = true;
                            KeyDown?.Invoke();
                            return (IntPtr)1;
                        }
                    }
                    else if ((msg == WM_KEYUP || msg == WM_SYSKEYUP) && isDown)
                    {
                        // Release is matched to our press, whatever the modifiers are now.
                        isDown = false;
                        KeyUp?.Invoke();
                        return (IntPtr)1;
                    }
                }
            }
            return CallNextHookEx(hookHandle, nCode, wParam, lParam);
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
