using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace YourTime
{
    public static class T
    {
        public static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public static long NowMs() { return (long)(DateTime.UtcNow - Epoch).TotalMilliseconds; }
        public static DateTime Local(long ms) { return Epoch.AddMilliseconds(ms).ToLocalTime(); }
        public static long MsOfLocal(DateTime local) { return (long)(local.ToUniversalTime() - Epoch).TotalMilliseconds; }
        public static int DayKey(DateTime d) { return d.Year * 10000 + d.Month * 100 + d.Day; }
    }

    /// <summary>Language and text helpers.</summary>
    public static class S
    {
        public static string Lang = "ar";
        public static bool Rtl { get { return Lang == "ar"; } }
        public static string L(string ar, string en) { return Rtl ? ar : en; }

        public static string Dur(double sec)
        {
            if (sec <= 0) return "0 " + L("د", "m");
            if (sec < 60) return L("أقل من دقيقة", "<1 m");
            int m = (int)Math.Round(sec / 60.0);
            if (m < 60) return m + " " + L("د", "m");
            int h = m / 60, mm = m % 60;
            return mm == 0 ? h + " " + L("س", "h") : h + " " + L("س", "h") + " " + mm + " " + L("د", "m");
        }

        static readonly string[] AR = { "الأحد", "الاثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت" };
        static readonly string[] EN = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        public static string Day(DayOfWeek d) { return (Rtl ? AR : EN)[(int)d]; }
        public static string Hm(int min) { return string.Format("{0:00}:{1:00}", (min / 60) % 24, min % 60); }
    }
}
