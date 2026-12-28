using System.Runtime.InteropServices;
using System.Text;

/// <summary>
/// This class is a monstrosity of stackoverflow stuff I found on the internet, it has one purpose KILL UI.
/// It goes through all open windows and checks their windows class name.
/// I found out here https://stackoverflow.com/questions/14522540/how-to-close-a-messagebox-after-several-seconds
/// that for a messagebox its #32770, (the stackoverflow tries to do similar stuff so I borrowed the idea of clossing a messagebox after an amount of time has passed)
/// When it found the window it tells it to close it.
/// </summary>
public static class UIdetector
{
    private const uint WM_CLOSE = 0x0010; // reference to where I got this on line 43
    
    // Some standard declerations needed:
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder className, int maxCount);

    // https://stackoverflow.com/questions/18526961/sendmessage-and-postmessage-which-one-is-better-to-use
    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, UInt32 msg, IntPtr wParam, IntPtr lParam);

    private static void FindAndCloseAllMessageBoxes()
    {
        // https://stackoverflow.com/questions/9235681/how-do-i-display-open-ie-tabs-as-dwm-thumbnails
        EnumWindows((hWnd, lParam) => //hWnd is the handle identifying the current window we are doing stuff for
        {
            StringBuilder className = new StringBuilder(256);
            GetClassName(hWnd, className, className.Capacity);

            if (className.ToString() == "#32770") // https://learn.microsoft.com/en-us/windows/win32/winauto/dialog-box#:~:text=The%20window%20class%20name%20for%20dialog%20boxes%20is%20%22%2332770%22.
                // https://stackoverflow.com/questions/9519206/give-a-windows-handle-native-how-to-close-the-windows-using-c
                PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero); //PostMessage seems to work better

            return true;
        }, IntPtr.Zero);
    }

    /// <summary>
    /// waits 'ms' and then closes all messagebox windows
    /// </summary>
    public static void CloseUI(int ms)
    {
        // see code snippet above highlighted text on webpage: https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.delay?view=net-11.0#:~:text=Elapsed%20milliseconds%3A%202501-,After%20the%20specified%20time%20delay%2C%20the%20task%20is%20completed,-in%20the%20RanToCompletion
        Task.Run(async () =>
        {
            await Task.Delay(ms);
            FindAndCloseAllMessageBoxes();
        });
    }
}