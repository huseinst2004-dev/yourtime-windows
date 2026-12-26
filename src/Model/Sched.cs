using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace YourTime
{
    public static class Sched
    {
        public static bool DayOn(Schedule s, DateTime d) { return (s.Days & (1 << (int)d.DayOfWeek)) != 0; }

        /// <summary>Finds the window instance (it may cross midnight) that contains t.</summary>
        public static bool Instance(Schedule s, DateTime t, out DateTime st, out DateTime en)
        {
            for (int back = 0; back <= 1; back++)
            {
                DateTime d = t.Date.AddDays(-back);
                if (!DayOn(s, d)) continue;
                st = d.AddMinutes(s.Start);
                en = s.End > s.Start ? d.AddMinutes(s.End) : d.AddDays(1).AddMinutes(s.End);
                if (t >= st && t < en) return true;
            }
            st = en = DateTime.MinValue; return false;
        }

        /// <summary>Window pieces (in minutes of the day) that fall on the given day.</summary>
        public static List<int[]> Pieces(Schedule s, DateTime day)
        {
            List<int[]> r = new List<int[]>();
            for (int back = 0; back <= 1; back++)
            {
                DateTime d = day.Date.AddDays(-back);
                if (!DayOn(s, d)) continue;
                DateTime st = d.AddMinutes(s.Start);
                DateTime en = s.End > s.Start ? d.AddMinutes(s.End) : d.AddDays(1).AddMinutes(s.End);
                DateTime a = st < day.Date ? day.Date : st;
                DateTime b = en > day.Date.AddDays(1) ? day.Date.AddDays(1) : en;
                if (b > a) r.Add(new int[] { (int)(a - day.Date).TotalMinutes, (int)(b - day.Date).TotalMinutes });
            }
            return r;
        }

        public static string DaysText(Schedule s)
        {
            if (s.Days == 0x7F) return S.L("كل يوم", "Every day");
            int[] order = { 6, 0, 1, 2, 3, 4, 5 };
            List<string> p = new List<string>();
            foreach (int i in order) if ((s.Days & (1 << i)) != 0) p.Add(S.Day((DayOfWeek)i));
            return string.Join(S.Rtl ? "، " : ", ", p.ToArray());
        }

        public static string Validate(Schedule s)
        {
            if (string.IsNullOrWhiteSpace(s.Name)) return S.L("اكتب اسماً للجدول", "Enter a name");
            if (s.Days == 0) return S.L("اختر يوماً واحداً على الأقل", "Pick at least one day");
            if (s.Start == s.End) return S.L("وقت البداية والنهاية متساويان", "Start and end are the same");
            if (s.Limit < 0 || s.Limit > 1440) return S.L("الحد غير صالح", "Invalid limit");
            return null;
        }
    }
}
