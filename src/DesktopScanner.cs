using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace KitsunePet
{
    public enum AppKind
    {
        Other,
        Browser,
        Code,
        Music,
        Chat,
        Game
    }

    public struct WindowPlatform
    {
        public IntPtr Handle;
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;
        public string Title;
        public string ProcessName;
        public AppKind Kind;
        public bool IsForeground;
    }

    public sealed class DesktopScanner
    {
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        private const int DWMWA_CLOAKED = 14;

        private readonly Dictionary<uint, string> _pidCache = new Dictionary<uint, string>();

        public List<WindowPlatform> Platforms { get; private set; }
        public bool MediaAppDetected { get; private set; }
        public bool GameAppDetected { get; private set; }
        public AppKind ActiveAppKind { get; private set; }

        public DesktopScanner()
        {
            Platforms = new List<WindowPlatform>();
        }

        private string GetProcessNameCached(uint pid)
        {
            string name;
            if (_pidCache.TryGetValue(pid, out name)) return name;
            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    name = p.ProcessName.ToLowerInvariant();
                }
            }
            catch
            {
                name = "";
            }
            if (_pidCache.Count > 200) _pidCache.Clear();
            _pidCache[pid] = name;
            return name;
        }

        private static AppKind ClassifyApp(string proc, string titleLower)
        {
            if (proc.Contains("spotify") || proc.Contains("vlc") || proc.Contains("foobar") ||
                titleLower.Contains("spotify") || titleLower.Contains("youtube") || titleLower.Contains("music"))
                return AppKind.Music;

            if (proc.Contains("code") || proc.Contains("antigravity") || proc.Contains("cursor") ||
                proc.Contains("devenv") || proc.Contains("windowsterminal") || proc.Contains("powershell") ||
                proc.Contains("cmd") || proc.Contains("idea") || proc.Contains("pycharm"))
                return AppKind.Code;

            if (proc.Contains("discord") || proc.Contains("telegram") || proc.Contains("whatsapp") ||
                proc.Contains("slack") || proc.Contains("teams"))
                return AppKind.Chat;

            if (proc.Contains("league") || proc.Contains("valorant") || proc.Contains("tlou") ||
                proc.Contains("steam") || proc.Contains("riot") || proc.Contains("cs2") ||
                proc.Contains("eldenring") || proc.Contains("cyberpunk") || proc.Contains("gta") ||
                proc.Contains("minecraft") || proc.Contains("javaw"))
                return AppKind.Game;

            if (proc.Contains("chrome") || proc.Contains("opera") || proc.Contains("msedge") ||
                proc.Contains("firefox") || proc.Contains("brave") || proc.Contains("vivaldi"))
                return AppKind.Browser;

            return AppKind.Other;
        }

        public void Refresh(IntPtr ownHandle)
        {
            List<WindowPlatform> found = new List<WindowPlatform>();
            bool hasMedia = false;
            bool hasGame = false;
            AppKind fgKind = AppKind.Other;
            IntPtr fgHwnd = GetForegroundWindow();
            Screen[] allScreens = Screen.AllScreens;

            EnumWindows((hWnd, lParam) =>
            {
                if (hWnd == ownHandle) return true;
                if (!IsWindowVisible(hWnd) || IsIconic(hWnd)) return true;

                int exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
                if ((exStyle & WS_EX_TOOLWINDOW) != 0) return true;

                int cloaked = 0;
                if (DwmGetWindowAttribute(hWnd, DWMWA_CLOAKED, out cloaked, sizeof(int)) == 0 && cloaked != 0)
                    return true;

                StringBuilder sb = new StringBuilder(140);
                if (GetWindowText(hWnd, sb, sb.Capacity) <= 0) return true;
                string title = sb.ToString();
                if (title == "Program Manager" || title == "Windows Input Experience") return true;

                uint pid = 0;
                GetWindowThreadProcessId(hWnd, out pid);
                string proc = GetProcessNameCached(pid);
                string titleLower = title.ToLowerInvariant();
                AppKind kind = ClassifyApp(proc, titleLower);

                if (kind == AppKind.Music) hasMedia = true;
                if (kind == AppKind.Game) hasGame = true;
                bool isFg = (hWnd == fgHwnd);
                if (isFg) fgKind = kind;

                RECT r;
                if (DwmGetWindowAttribute(hWnd, DWMWA_EXTENDED_FRAME_BOUNDS, out r, Marshal.SizeOf(typeof(RECT))) != 0)
                {
                    if (!GetWindowRect(hWnd, out r)) return true;
                }

                int w = r.Right - r.Left;
                int h = r.Bottom - r.Top;
                if (w < 190 || h < 110) return true;

                // Find which monitor this window belongs to (supports 1, 2, 3+ monitors seamlessly!)
                Rectangle monWork = Screen.PrimaryScreen.WorkingArea;
                int midX = (r.Left + r.Right) / 2;
                int midY = (r.Top + r.Bottom) / 2;
                for (int i = 0; i < allScreens.Length; i++)
                {
                    if (allScreens[i].Bounds.Contains(midX, midY))
                    {
                        monWork = allScreens[i].WorkingArea;
                        break;
                    }
                }

                // Allow climbing onto any window whose top edge has room for the fox (even maximized windows sit slightly below top if needed; non-maximized windows are prime platforms!)
                if (r.Top >= monWork.Top + 36 && r.Top <= monWork.Bottom - 56)
                {
                    found.Add(new WindowPlatform
                    {
                        Handle = hWnd,
                        Left = Math.Max(monWork.Left + 8, r.Left + 12),
                        Right = Math.Min(monWork.Right - 8, r.Right - 12),
                        Top = r.Top,
                        Bottom = r.Bottom,
                        Title = title,
                        ProcessName = proc,
                        Kind = kind,
                        IsForeground = isFg
                    });
                }

                return found.Count < 20;
            }, IntPtr.Zero);

            Platforms = found;
            MediaAppDetected = hasMedia;
            GameAppDetected = hasGame;
            ActiveAppKind = fgKind;
        }
    }
}
