using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace YourTime
{
    /// <summary>Samples the foreground app once a second. Window titles are never read.</summary>
    public class Tracker
    {
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [StructLayout(LayoutKind.Sequential)] struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
        [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUTINFO p);

        Store st; public string Cur; public bool Paused; long curStart, lastTick, lastCheck;
        public Tracker(Store s) { st = s; }

        static long IdleMs()
        {
            LASTINPUTINFO i = new LASTINPUTINFO(); i.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (!GetLastInputInfo(ref i)) return 0;
            return unchecked((uint)Environment.TickCount - i.dwTime);
        }

        string Foreground()
        {
            IntPtr h = GetForegroundWindow(); if (h == IntPtr.Zero) return null;
            uint pid; GetWindowThreadProcessId(h, out pid); if (pid == 0) return null;
            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    string n = p.ProcessName.ToLowerInvariant();
                    if (!st.Names.ContainsKey(n))
                    {
                        string d = "";
                        try { d = p.MainModule.FileVersionInfo.FileDescription; } catch { }
                        st.SetName(n, string.IsNullOrEmpty(d) ? n : d.Trim());
                    }
                    return n;
                }
            }
            catch { return null; }
        }

        void Close(long end)
        {
            if (Cur != null && end - curStart >= 2000) st.AddSpan(Cur, curStart, end);
            Cur = null;
        }

        public void Tick()
        {
            long now = T.NowMs();
            if (lastTick != 0 && now - lastTick > 15000) Close(lastTick); // sleep or hang
            lastTick = now;
            long idle = IdleMs();
            bool idleNow = idle >= st.IdleMin * 60000L;
            string app = null;
            if (!Paused && !idleNow) { app = Foreground(); if (app != null && st.Excluded.Contains(app)) app = null; }
            if (!string.Equals(app, Cur, StringComparison.Ordinal))
            {
                Close(idleNow ? Math.Max(curStart, now - idle) : now);
                if (app != null) { Cur = app; curStart = now; lastCheck = now; }
            }
            else if (Cur != null && now - lastCheck >= 60000)
            {
                st.AddSpan(Cur, curStart, now); curStart = now; lastCheck = now;
            }
        }

        public void Stop() { Close(T.NowMs()); }
    }
}
