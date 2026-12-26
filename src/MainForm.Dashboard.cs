using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YourTime
{
    public partial class MainForm : Form
    {
        // ---------------------------------------------------------------- dashboard
        Panel PageDash()
        {
            Panel p = Page();
            dHead = Lbl("", Th.FH, Th.Text, 44); dSub = Lbl("", Th.FS, Th.Muted, 28);
            dStats = new Stats(); dStats.Height = 116;
            dLine = new Timeline(); dLine.Height = 116;
            dApps = new AppList(); dApps.Empty = S.L("لا يوجد استخدام مسجّل اليوم بعد", "No use recorded today yet");
            dScheds = new SchedRows(); dScheds.Empty = S.L("لا جداول بعد. أضف جدولاً من صفحة الجداول.", "No schedules yet. Add one from the Schedules page.");
            dScheds.Toggled += delegate(int id) { ToggleSched(id); };
            Stack(p, dHead, dSub, dStats, Gap(12), dLine, Gap(16), Lbl(S.L("أكثر التطبيقات استخداماً اليوم", "Most used today"), Th.FT, Th.Text, 36), dApps, Gap(16),
                Lbl(S.L("الجداول", "Schedules"), Th.FT, Th.Text, 36), dScheds);
            return p;
        }

        void ToggleSched(int id)
        {
            foreach (Schedule s in st.Schedules) if (s.Id == id) s.On = !s.On;
            st.SaveSchedules(); RefreshAll();
        }

        List<SchedItem> SchedItems(bool detail)
        {
            List<SchedItem> l = new List<SchedItem>(); DateTime now = DateTime.Now;
            foreach (Schedule s in st.Schedules)
            {
                SchedItem it = new SchedItem(); it.Id = s.Id; it.Name = s.Name; it.Kind = s.Kind; it.On = s.On;
                it.Detail = (s.Kind == 0 ? S.L("نشاط", "Active") : S.L("راحة", "Rest")) + " · " + S.Hm(s.Start) + " – " + S.Hm(s.End) + " · " + Sched.DaysText(s)
                    + (s.Limit > 0 ? " · " + S.L("الحد ", "limit ") + S.Dur(s.Limit * 60) : "");
                DateTime a, b;
                if (!s.On) it.Status = S.L("متوقف", "Off");
                else if (Sched.Instance(s, now, out a, out b))
                {
                    double used = st.Overlap(a, now);
                    if (s.Kind == 1) { it.Status = used > 60 ? S.L("استخدمت ", "Used ") + S.Dur(used) + S.L(" في الراحة", " during rest") : S.L("الآن وقت راحة", "Rest time now"); it.StatusColor = used > 60 ? Th.Warn : Th.Rest; }
                    else if (s.Limit > 0) { it.Status = S.Dur(used) + " / " + S.Dur(s.Limit * 60); it.StatusColor = used >= s.Limit * 60 ? Th.Bad : Th.Active; }
                    else { it.Status = S.L("نشط الآن · ", "Active now · ") + S.Dur(used); it.StatusColor = Th.Active; }
                }
                else it.Status = S.L("خارج وقته الآن", "Outside its hours");
                l.Add(it);
            }
            return l;
        }

        void RefreshDash()
        {
            DateTime now = DateTime.Now;
            dHead.Text = S.L("اليوم", "Today") + " · " + now.ToString(S.Rtl ? "dddd d/M" : "ddd, MMM d", S.Rtl ? new System.Globalization.CultureInfo("ar-IQ") : System.Globalization.CultureInfo.InvariantCulture);
            dSub.Text = tr.Paused ? S.L("التتبع متوقف مؤقتاً", "Tracking is paused")
                : (tr.Cur != null ? S.L("الآن: ", "Now: ") + st.Display(tr.Cur) : S.L("لا نشاط حالياً (خمول أو تطبيق مستبعد)", "No activity right now (idle or excluded app)"));
            double today = st.DayTotal(now, null), yest = st.DayTotal(now.AddDays(-1), null);
            Stat a = new Stat(); a.Title = S.L("وقت الشاشة اليوم", "Screen time today"); a.Value = S.Dur(today);
            if (yest > 0)
            {
                double pc = (today - yest) / yest * 100; a.Sub = S.L("مقارنة بالأمس: ", "vs yesterday: ") + (pc >= 0 ? "+" : "") + Math.Round(pc) + "%"; a.SubColor = pc > 15 ? Th.Warn : Th.Active;
            }
            else a.Sub = S.L("لا بيانات للأمس", "No data for yesterday");
            Stat b = new Stat(); b.Title = S.L("أمس", "Yesterday"); b.Value = S.Dur(yest); b.Sub = S.L("المتوسط 7 أيام: ", "7-day avg: ") + S.Dur(Avg(now, 7));
            double[] hr = st.Hourly(now, null); int peak = 0; for (int i = 1; i < 24; i++) if (hr[i] > hr[peak]) peak = i;
            Stat c = new Stat(); c.Title = S.L("ساعة الذروة اليوم", "Peak hour today"); c.Value = hr[peak] > 0 ? peak.ToString("00") + ":00" : "—"; c.Sub = hr[peak] > 0 ? S.Dur(hr[peak]) : "";
            dStats.Cards = new Stat[] { a, b, c }; dStats.Invalidate();

            dLine.Active.Clear(); dLine.Rest.Clear(); dLine.Use.Clear();
            foreach (Schedule s in st.Schedules) if (s.On) foreach (int[] pc in Sched.Pieces(s, now)) (s.Kind == 0 ? dLine.Active : dLine.Rest).Add(pc);
            int[] last = null;
            foreach (Sess x in st.Day(now))
            {
                int m0 = (int)(T.Local(x.S) - now.Date).TotalMinutes, m1 = (int)Math.Ceiling((T.Local(x.E) - now.Date).TotalMinutes);
                if (last != null && m0 - last[1] <= 1) last[1] = Math.Max(last[1], m1); else { last = new int[] { m0, m1 }; dLine.Use.Add(last); }
            }
            dLine.NowMin = (int)(now - now.Date).TotalMinutes; dLine.Invalidate();

            dApps.SetRows(TopApps(st.Apps(now.Date, 1), 6)); dScheds.SetItems(SchedItems(false));
        }

        double Avg(DateTime from, int n) { double t = 0; for (int i = 1; i <= n; i++) t += st.DayTotal(from.AddDays(-i), null); return t / n; }

        List<AppRow> TopApps(List<KeyValuePair<string, double>> src, int n)
        {
            List<AppRow> r = new List<AppRow>();
            for (int i = 0; i < src.Count && i < n; i++) { AppRow x = new AppRow(); x.Key = src[i].Key; x.Name = st.Display(src[i].Key); x.Sec = src[i].Value; r.Add(x); }
            return r;
        }
    }
}
