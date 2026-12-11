using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace KitsunePet
{
    public struct WindowPlatform
    {
        public IntPtr Handle;
        public int Left;
        public int Right;
        public int Top;
        public string Title;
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
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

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

        public List<WindowPlatform> Platforms { get; private set; }
        public bool MediaAppDetected { get; private set; }

        public DesktopScanner()
        {
            Platforms = new List<WindowPlatform>();
        }

        public void Refresh(IntPtr ownHandle)
        {
            List<WindowPlatform> found = new List<WindowPlatform>();
            bool hasMedia = false;
            System.Drawing.Rectangle work = Screen.PrimaryScreen.WorkingArea;

            EnumWindows((hWnd, lParam) =>
            {
                if (hWnd == ownHandle) return true;
                if (!IsWindowVisible(hWnd) || IsIconic(hWnd)) return true;

                int exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
                if ((exStyle & WS_EX_TOOLWINDOW) != 0) return true;

                int cloaked = 0;
                if (DwmGetWindowAttribute(hWnd, DWMWA_CLOAKED, out cloaked, sizeof(int)) == 0 && cloaked != 0)
                    return true;

                StringBuilder sb = new StringBuilder(128);
                if (GetWindowText(hWnd, sb, sb.Capacity) <= 0) return true;
                string title = sb.ToString();
                if (title == "Program Manager" || title == "Windows Input Experience") return true;

                string lower = title.ToLowerInvariant();
                if (lower.Contains("spotify") || lower.Contains("youtube") || lower.Contains("vlc") || lower.Contains("music"))
                {
                    hasMedia = true;
                }

                RECT r;
                if (DwmGetWindowAttribute(hWnd, DWMWA_EXTENDED_FRAME_BOUNDS, out r, Marshal.SizeOf(typeof(RECT))) != 0)
                {
                    if (!GetWindowRect(hWnd, out r)) return true;
                }

                int w = r.Right - r.Left;
                int h = r.Bottom - r.Top;
                // Only realistic climbable desktop windows (not maximized flush against top edge, wide enough to walk on)
                if (w >= 180 && h >= 100 && r.Top >= work.Top + 45 && r.Top <= work.Bottom - 60)
                {
                    found.Add(new WindowPlatform
                    {
                        Handle = hWnd,
                        Left = Math.Max(work.Left + 8, r.Left + 10),
                        Right = Math.Min(work.Right - 8, r.Right - 10),
                        Top = r.Top,
                        Title = title
                    });
                }

                return found.Count < 14;
            }, IntPtr.Zero);

            Platforms = found;
            MediaAppDetected = hasMedia;
        }
    }
}
