using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace PiPCrunchy.Helpers;

/// <summary>
/// Helper class for advanced window manipulation using Win32 API
/// </summary>
public static class WindowHelper
{
    #region Win32 Constants
    private const int HWND_TOPMOST = -1;
    private const int HWND_NOTOPMOST = -2;
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_SHOWWINDOW = 0x0040;
    #endregion

    #region Win32 API Imports
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);
    #endregion

    /// <summary>
    /// Makes a window always stay on top using Win32 API
    /// This is more aggressive than WPF's Topmost property
    /// </summary>
    /// <param name="window">The WPF window to make topmost</param>
    public static void SetAlwaysOnTop(Window window)
    {
        if (window == null)
            throw new ArgumentNullException(nameof(window));

        var helper = new WindowInteropHelper(window);
        IntPtr hwnd = helper.Handle;

        if (hwnd == IntPtr.Zero)
        {
            // Window not yet created, wait for it
            window.SourceInitialized += (s, e) =>
            {
                var h = new WindowInteropHelper(window);
                SetWindowPos(h.Handle, new IntPtr(HWND_TOPMOST), 0, 0, 0, 0,
                    SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
            };
        }
        else
        {
            SetWindowPos(hwnd, new IntPtr(HWND_TOPMOST), 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
        }
    }

    /// <summary>
    /// Removes the always-on-top status from a window
    /// </summary>
    /// <param name="window">The WPF window to remove topmost from</param>
    public static void RemoveAlwaysOnTop(Window window)
    {
        if (window == null)
            throw new ArgumentNullException(nameof(window));

        var helper = new WindowInteropHelper(window);
        IntPtr hwnd = helper.Handle;

        if (hwnd != IntPtr.Zero)
        {
            SetWindowPos(hwnd, new IntPtr(HWND_NOTOPMOST), 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
        }
    }

    /// <summary>
    /// Forces a window to be refreshed to the topmost position
    /// Useful for maintaining topmost status when other windows try to take focus
    /// </summary>
    /// <param name="window">The WPF window to refresh</param>
    public static void RefreshTopmostStatus(Window window)
    {
        if (window == null || !window.Topmost)
            return;

        var helper = new WindowInteropHelper(window);
        IntPtr hwnd = helper.Handle;

        if (hwnd != IntPtr.Zero)
        {
            // Remove and re-add topmost to force refresh
            SetWindowPos(hwnd, new IntPtr(HWND_NOTOPMOST), 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            SetWindowPos(hwnd, new IntPtr(HWND_TOPMOST), 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
        }
    }
}
