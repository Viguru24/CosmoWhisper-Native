using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace CosmoWhisper.Helpers
{
    public enum DashboardToggleAction
    {
        CreateAndShow,
        ShowAndFocus,
        Hide
    }

    /// <summary>
    /// DPI-aware window placement, visibility/occlusion detection, and foreground recovery helpers
    /// for CosmoWhisper desktop windows.
    /// </summary>
    public static class WindowPlacementHelper
    {
        private const uint GW_HWNDPREV = 3;
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int DWMWA_CLOAKED = 14;
        private const int SW_RESTORE = 9;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        /// <summary>
        /// Pure decision function for clicking the widget gear button.
        /// Only hides the dashboard when it is currently visible, not minimized, on-screen, and unobscured.
        /// </summary>
        public static DashboardToggleAction DecideDashboardToggleAction(
            bool hasInstance,
            bool isClosed,
            bool isVisible,
            WindowState windowState,
            bool isOnScreen,
            bool isObscured)
        {
            if (!hasInstance || isClosed)
            {
                return DashboardToggleAction.CreateAndShow;
            }

            if (!isVisible || windowState == WindowState.Minimized || !isOnScreen || isObscured)
            {
                return DashboardToggleAction.ShowAndFocus;
            }

            return DashboardToggleAction.Hide;
        }

        /// <summary>
        /// Converts a physical-pixel rectangle (such as WinForms Screen.WorkingArea) into WPF DIPs.
        /// </summary>
        public static Rect PhysicalToDip(System.Drawing.Rectangle physicalRect, double dpiScaleX, double dpiScaleY)
        {
            double sx = double.IsFinite(dpiScaleX) && dpiScaleX > 0.01 ? dpiScaleX : 1.0;
            double sy = double.IsFinite(dpiScaleY) && dpiScaleY > 0.01 ? dpiScaleY : 1.0;

            return new Rect(
                physicalRect.Left / sx,
                physicalRect.Top / sy,
                Math.Max(0, physicalRect.Width / sx),
                Math.Max(0, physicalRect.Height / sy));
        }

        /// <summary>
        /// Returns true if the window rectangle has a meaningful visible portion and reachable caption bar
        /// on at least one monitor working area (in WPF DIPs).
        /// </summary>
        public static bool IsWindowRectOnAnyWorkArea(
            Rect windowRect,
            IReadOnlyList<Rect> workAreasDip,
            double minVisibleWidth = 120,
            double minVisibleHeight = 60)
        {
            if (workAreasDip == null || workAreasDip.Count == 0)
            {
                return false;
            }

            if (windowRect.IsEmpty ||
                !double.IsFinite(windowRect.Left) ||
                !double.IsFinite(windowRect.Top) ||
                !double.IsFinite(windowRect.Width) ||
                !double.IsFinite(windowRect.Height) ||
                windowRect.Width <= 0 ||
                windowRect.Height <= 0)
            {
                return false;
            }

            double requiredW = Math.Min(minVisibleWidth, windowRect.Width);
            double requiredH = Math.Min(minVisibleHeight, windowRect.Height);

            foreach (var area in workAreasDip)
            {
                if (area.IsEmpty || area.Width <= 0 || area.Height <= 0) continue;

                var intersection = Rect.Intersect(windowRect, area);
                if (intersection.IsEmpty) continue;

                bool captionReachable = windowRect.Top >= area.Top - 20 && windowRect.Top <= area.Bottom - 40;
                if (intersection.Width >= requiredW && intersection.Height >= requiredH && captionReachable)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Computes a guaranteed on-screen (Left, Top) position in WPF DIPs.
        /// Keeps the current position when already on-screen; otherwise centers and clamps onto the preferred monitor.
        /// </summary>
        public static System.Windows.Point ComputeSafeWindowPosition(
            Rect windowRect,
            IReadOnlyList<Rect> workAreasDip,
            Rect? preferredWorkAreaDip = null)
        {
            if (IsWindowRectOnAnyWorkArea(windowRect, workAreasDip))
            {
                return new System.Windows.Point(windowRect.Left, windowRect.Top);
            }

            Rect target = Rect.Empty;
            if (preferredWorkAreaDip.HasValue && !preferredWorkAreaDip.Value.IsEmpty &&
                preferredWorkAreaDip.Value.Width > 0 && preferredWorkAreaDip.Value.Height > 0)
            {
                target = preferredWorkAreaDip.Value;
            }
            else if (workAreasDip != null && workAreasDip.Count > 0)
            {
                target = workAreasDip[0];
            }

            if (target.IsEmpty)
            {
                return new System.Windows.Point(100, 100);
            }

            double width = double.IsFinite(windowRect.Width) && windowRect.Width > 0 ? windowRect.Width : 1100;
            double height = double.IsFinite(windowRect.Height) && windowRect.Height > 0 ? windowRect.Height : 760;

            double centeredLeft = target.Left + (target.Width - width) / 2.0;
            double centeredTop = target.Top + (target.Height - height) / 2.0;

            double maxLeft = Math.Max(target.Left, target.Right - width);
            double maxTop = Math.Max(target.Top, target.Bottom - height);

            double safeLeft = Math.Clamp(centeredLeft, target.Left, maxLeft);
            double safeTop = Math.Clamp(centeredTop, target.Top, maxTop);

            return new System.Windows.Point(safeLeft, safeTop);
        }

        /// <summary>
        /// Pure geometry test determining whether any higher-Z-order occluder substantially covers target.
        /// </summary>
        public static bool IsRectSubstantiallyCovered(
            Rect target,
            IEnumerable<Rect> occludersAbove,
            double coverageThreshold = 0.25)
        {
            if (target.IsEmpty || target.Width <= 0 || target.Height <= 0 || occludersAbove == null)
            {
                return false;
            }

            double targetArea = target.Width * target.Height;
            var center = new System.Windows.Point(target.Left + target.Width / 2.0, target.Top + target.Height / 2.0);

            foreach (var occluder in occludersAbove)
            {
                if (occluder.IsEmpty || occluder.Width <= 0 || occluder.Height <= 0) continue;

                var intersection = Rect.Intersect(target, occluder);
                if (intersection.IsEmpty) continue;

                double overlapRatio = (intersection.Width * intersection.Height) / targetArea;
                if (overlapRatio >= coverageThreshold)
                {
                    return true;
                }

                if (occluder.Contains(center) && overlapRatio >= 0.15)
                {
                    return true;
                }
            }

            return false;
        }

        public static (double ScaleX, double ScaleY) GetDpiScale(Visual? primaryVisual, Visual? fallbackVisual = null)
        {
            try
            {
                foreach (var visual in new[] { primaryVisual, fallbackVisual })
                {
                    if (visual == null) continue;

                    var source = PresentationSource.FromVisual(visual);
                    if (source?.CompositionTarget != null)
                    {
                        var matrix = source.CompositionTarget.TransformToDevice;
                        if (matrix.M11 > 0.01 && matrix.M22 > 0.01)
                        {
                            return (matrix.M11, matrix.M22);
                        }
                    }
                }

                if (primaryVisual != null)
                {
                    var dpi = VisualTreeHelper.GetDpi(primaryVisual);
                    if (dpi.DpiScaleX > 0.01 && dpi.DpiScaleY > 0.01)
                    {
                        return (dpi.DpiScaleX, dpi.DpiScaleY);
                    }
                }
            }
            catch
            {
                // Fall back to 1.0 DPI scale safely.
            }

            return (1.0, 1.0);
        }

        public static IReadOnlyList<Rect> GetAllWorkAreasDip(Visual? primaryVisual, Visual? fallbackVisual = null)
        {
            var (scaleX, scaleY) = GetDpiScale(primaryVisual, fallbackVisual);
            var areas = new List<Rect>();

            try
            {
                var primary = System.Windows.Forms.Screen.PrimaryScreen;
                if (primary != null)
                {
                    areas.Add(PhysicalToDip(primary.WorkingArea, scaleX, scaleY));
                }

                foreach (var screen in System.Windows.Forms.Screen.AllScreens)
                {
                    if (primary != null && screen.DeviceName == primary.DeviceName) continue;
                    areas.Add(PhysicalToDip(screen.WorkingArea, scaleX, scaleY));
                }
            }
            catch
            {
                areas.Add(new Rect(0, 0, SystemParameters.WorkArea.Width, SystemParameters.WorkArea.Height));
            }

            return areas;
        }

        public static Rect? GetPreferredWorkAreaDip(Window? anchorWindow, Visual? targetVisual)
        {
            var (scaleX, scaleY) = GetDpiScale(targetVisual, anchorWindow);
            try
            {
                System.Windows.Forms.Screen? screen = null;

                if (anchorWindow != null)
                {
                    var anchorHandle = new WindowInteropHelper(anchorWindow).Handle;
                    if (anchorHandle != IntPtr.Zero)
                    {
                        screen = System.Windows.Forms.Screen.FromHandle(anchorHandle);
                    }
                }

                screen ??= System.Windows.Forms.Screen.FromPoint(System.Windows.Forms.Cursor.Position);
                screen ??= System.Windows.Forms.Screen.PrimaryScreen;

                if (screen != null)
                {
                    return PhysicalToDip(screen.WorkingArea, scaleX, scaleY);
                }
            }
            catch
            {
                // Fall back to primary work area.
            }

            return null;
        }

        /// <summary>
        /// Walks the Win32 Z-order above targetWindow to determine whether another visible non-tool window
        /// from another process substantially obscures it.
        /// </summary>
        public static bool IsWindowSubstantiallyObscured(Window targetWindow, Window? ignoreWindow = null)
        {
            try
            {
                var targetHwnd = new WindowInteropHelper(targetWindow).Handle;
                if (targetHwnd == IntPtr.Zero || !IsWindowVisible(targetHwnd) || IsIconic(targetHwnd))
                {
                    return true;
                }

                if (!GetWindowRect(targetHwnd, out var targetRectRaw))
                {
                    return false;
                }

                var targetRect = new Rect(
                    targetRectRaw.Left,
                    targetRectRaw.Top,
                    Math.Max(0, targetRectRaw.Right - targetRectRaw.Left),
                    Math.Max(0, targetRectRaw.Bottom - targetRectRaw.Top));

                var ignoreHwnd = ignoreWindow != null ? new WindowInteropHelper(ignoreWindow).Handle : IntPtr.Zero;
                uint currentPid = (uint)Environment.ProcessId;
                var occluders = new List<Rect>();
                var classBuf = new StringBuilder(64);

                IntPtr current = GetWindow(targetHwnd, GW_HWNDPREV);
                int guard = 0;
                while (current != IntPtr.Zero && guard++ < 500)
                {
                    if (current != ignoreHwnd && IsWindowVisible(current) && !IsIconic(current))
                    {
                        GetWindowThreadProcessId(current, out uint pid);
                        if (pid != currentPid)
                        {
                            int exStyle = GetWindowLong(current, GWL_EXSTYLE);
                            bool isTool = (exStyle & WS_EX_TOOLWINDOW) != 0;
                            bool isClickThrough = (exStyle & (WS_EX_LAYERED | WS_EX_TRANSPARENT)) == (WS_EX_LAYERED | WS_EX_TRANSPARENT);

                            int cloaked = 0;
                            _ = DwmGetWindowAttribute(current, DWMWA_CLOAKED, out cloaked, sizeof(int));

                            if (!isTool && !isClickThrough && cloaked == 0)
                            {
                                classBuf.Clear();
                                GetClassName(current, classBuf, classBuf.Capacity);
                                string cls = classBuf.ToString();

                                if (cls != "Progman" && cls != "WorkerW" && cls != "Shell_TrayWnd" && cls != "Shell_SecondaryTrayWnd")
                                {
                                    if (GetWindowRect(current, out var r))
                                    {
                                        int w = r.Right - r.Left;
                                        int h = r.Bottom - r.Top;
                                        if (w > 1 && h > 1)
                                        {
                                            occluders.Add(new Rect(r.Left, r.Top, w, h));
                                        }
                                    }
                                }
                            }
                        }
                    }

                    current = GetWindow(current, GW_HWNDPREV);
                }

                return IsRectSubstantiallyCovered(targetRect, occluders);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Reliably restores, shows, activates, and raises a WPF window to the foreground.
        /// </summary>
        public static void BringWindowToFront(Window window, bool keepTopmost)
        {
            if (window.WindowState == WindowState.Minimized)
            {
                window.WindowState = WindowState.Normal;
            }

            if (!window.IsVisible)
            {
                window.Show();
            }

            if (window.WindowState == WindowState.Minimized)
            {
                window.WindowState = WindowState.Normal;
            }

            var hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd != IntPtr.Zero && IsIconic(hwnd))
            {
                ShowWindow(hwnd, SW_RESTORE);
            }

            if (keepTopmost)
            {
                window.Topmost = false;
                window.Topmost = true;
            }
            else
            {
                window.Topmost = true;
                window.Activate();
                window.Topmost = false;
            }

            window.Activate();
            window.Focus();

            if (hwnd != IntPtr.Zero)
            {
                try
                {
                    SetForegroundWindow(hwnd);
                }
                catch
                {
                    // SetForegroundWindow can be restricted by Windows foreground lock; Topmost pulse already raised it.
                }
            }
        }
    }
}
