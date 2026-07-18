// Reads Enhanced Map pos.log vitals and pushes them to Enhanced Map via UOAssist WM messages.
// Built for TazUO bridge (Legion cannot use ctypes / System.Diagnostics).

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

internal static class Program
{
    private const uint MSG_MANA_MAXMANA = 0x400 + 305;
    private const uint MSG_HP_MAXHP = 0x400 + 309;
    private const uint MSG_STAM_MAXSTAM = 0x400 + 310;

    private static readonly Mutex SingleInstance = new Mutex(true, @"Local\TazUO-UOSAStatsStable");

    private static void Main()
    {
        if (!SingleInstance.WaitOne(0, false))
            return;

        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string mapDir = Path.GetFullPath(Path.Combine(baseDir, ".."));
        string posLog = Path.Combine(mapDir, "logs", "pos.log");

        string lastLine = null;
        IntPtr hwnd = IntPtr.Zero;

        while (true)
        {
            try
            {
                if (hwnd == IntPtr.Zero || !IsWindow(hwnd))
                    hwnd = FindEnhancedMapWindow();

                if (hwnd != IntPtr.Zero && File.Exists(posLog))
                {
                    string line = null;
                    using (var fs = new FileStream(posLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var reader = new StreamReader(fs))
                        line = reader.ReadLine();

                    if (!string.IsNullOrEmpty(line) && line != lastLine)
                    {
                        int hits, maxHits, stam, maxStam, mana, maxMana;
                        if (TryParseVitals(line, out hits, out maxHits, out stam, out maxStam, out mana, out maxMana))
                        {
                            PostMessage(hwnd, MSG_HP_MAXHP, new IntPtr(maxHits), new IntPtr(hits));
                            PostMessage(hwnd, MSG_STAM_MAXSTAM, new IntPtr(maxStam), new IntPtr(stam));
                            PostMessage(hwnd, MSG_MANA_MAXMANA, new IntPtr(maxMana), new IntPtr(mana));
                            lastLine = line;
                        }
                    }
                }
            }
            catch
            {
                // keep running
            }

            Thread.Sleep(100);
        }
    }

    private static bool TryParseVitals(
        string line,
        out int hits,
        out int maxHits,
        out int stam,
        out int maxStam,
        out int mana,
        out int maxMana)
    {
        hits = maxHits = stam = maxStam = mana = maxMana = 0;
        int start = line.IndexOf("XY:", StringComparison.Ordinal);
        int end = line.IndexOf('!');
        if (start < 0 || end <= start)
            return false;

        string payload = line.Substring(start + 3, end - (start + 3));
        string[] args = payload.Split('|');
        // map|x|y|hits|maxhits|stam|maxstam|mana|maxmana
        if (args.Length < 9)
            return false;

        return int.TryParse(args[3], out hits)
            && int.TryParse(args[4], out maxHits)
            && int.TryParse(args[5], out stam)
            && int.TryParse(args[6], out maxStam)
            && int.TryParse(args[7], out mana)
            && int.TryParse(args[8], out maxMana);
    }

    private static IntPtr FindEnhancedMapWindow()
    {
        IntPtr found = IntPtr.Zero;
        EnumWindows((h, _) =>
        {
            if (!IsWindowVisible(h))
                return true;

            var sb = new StringBuilder(512);
            GetWindowText(h, sb, sb.Capacity);
            string title = sb.ToString();
            if (title.StartsWith("Enhanced Map", StringComparison.Ordinal))
            {
                found = h;
                return false;
            }

            return true;
        }, IntPtr.Zero);
        return found;
    }

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
}
