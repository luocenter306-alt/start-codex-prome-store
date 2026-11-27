using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace DragonLauncher
{
    public static class WindowProbe
    {
        private delegate bool EnumWindowsCallback(IntPtr window, IntPtr parameter);
        [StructLayout(LayoutKind.Sequential)]
        private struct Rect { public int Left, Top, Right, Bottom; }
        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr parameter);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr window);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr window);
        [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr window, uint command);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint pid);
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr window, out Rect rectangle);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLong(IntPtr window, int index);
        [DllImport("user32.dll")] private static extern IntPtr SendMessageTimeout(IntPtr window, uint message, IntPtr wparam, IntPtr lparam, uint flags, uint timeout, out IntPtr result);
        [DllImport("dwmapi.dll")] private static extern int DwmGetWindowAttribute(IntPtr window, uint attribute, out int value, int size);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern int GetApplicationUserModelId(IntPtr process, ref uint length, StringBuilder id);
        [DllImport("user32.dll")] private static extern bool ShowWindowAsync(IntPtr window, int command);
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr window);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern bool QueryFullProcessImageName(IntPtr process, uint flags, StringBuilder name, ref uint length);

        public static string ProcessPath(uint pid)
        {
            try
            {
                using (var process = Process.GetProcessById((int)pid))
                {
                    var path = new StringBuilder(32768); uint length = (uint)path.Capacity;
                    return QueryFullProcessImageName(process.Handle, 0, path, ref length) ? path.ToString() : null;
                }
            }
            catch { return null; }
        }

        public static IntPtr[] List(string executablePath, string appId, bool includeMinimized)
        {
            var matches = new List<IntPtr>();
            EnumWindows(delegate(IntPtr window, IntPtr unused)
            {
                bool minimized = IsIconic(window);
                if (!IsWindowVisible(window) || (!includeMinimized && minimized) || GetWindow(window, 4) != IntPtr.Zero ||
                    (GetWindowLong(window, -20) & 0x80) != 0) return true;
                Rect client;
                // Minimized windows can have a zero-sized client rect and be DWM cloaked;
                // they still belong to the existing startup cycle.
                if (!minimized && (!GetClientRect(window, out client) || client.Right - client.Left < 300 || client.Bottom - client.Top < 200)) return true;
                int cloaked;
                if (!minimized && DwmGetWindowAttribute(window, 14, out cloaked, sizeof(int)) == 0 && cloaked != 0) return true;
                uint pid; GetWindowThreadProcessId(window, out pid);
                if (Matches(pid, 0, executablePath, appId)) matches.Add(window);
                return true;
            }, IntPtr.Zero);
            return matches.ToArray();
        }

        public static bool IsReady(IntPtr window)
        {
            if (!IsWindowVisible(window) || IsIconic(window)) return false;
            IntPtr result;
            return SendMessageTimeout(window, 0, IntPtr.Zero, IntPtr.Zero, 0x22, 100, out result) != IntPtr.Zero;
        }

        public static IntPtr Find(uint activationPid, string executablePath, string appId)
        {
            foreach (var window in List(executablePath, appId, false))
                if (IsReady(window)) return window;
            return IntPtr.Zero;
        }

        public static bool Matches(uint pid, uint activationPid, string executablePath, string appId)
        {
            if (pid == 0 || pid == (uint)Process.GetCurrentProcess().Id) return false;
            // The activated Electron process may forward to an existing instance or child.
            try
            {
                using (var process = Process.GetProcessById((int)pid))
                {
                    if (!string.IsNullOrWhiteSpace(executablePath))
                    {
                        return string.Equals(ProcessPath(pid), executablePath, StringComparison.OrdinalIgnoreCase);
                    }
                    if (string.IsNullOrWhiteSpace(appId)) return false;
                    // Packaged CLI/helper processes can inherit identity. Only the desktop
                    // app executable under this package family's WindowsApps directory qualifies.
                    string image = ProcessPath(pid);
                    int separator = appId.IndexOf('!');
                    string family = separator >= 0 ? appId.Substring(0, separator) : appId;
                    int familySeparator = family.LastIndexOf('_');
                    if (image == null || familySeparator <= 0 ||
                        image.IndexOf("\\WindowsApps\\" + family.Substring(0, familySeparator) + "_", StringComparison.OrdinalIgnoreCase) < 0 ||
                        image.IndexOf("__" + family.Substring(familySeparator + 1) + "\\", StringComparison.OrdinalIgnoreCase) < 0 ||
                        !image.EndsWith("\\app\\ChatGPT.exe", StringComparison.OrdinalIgnoreCase)) return false;
                    uint length = 0;
                    if (GetApplicationUserModelId(process.Handle, ref length, null) != 122 || length == 0 || length > 1024) return false;
                    var id = new StringBuilder((int)length);
                    return GetApplicationUserModelId(process.Handle, ref length, id) == 0 &&
                        string.Equals(id.ToString(), appId, StringComparison.OrdinalIgnoreCase);
                }
            }
            catch { return false; }
        }

        public static void BringForward(IntPtr window)
        {
            ShowWindowAsync(window, 9);
            SetForegroundWindow(window);
        }
    }
}
