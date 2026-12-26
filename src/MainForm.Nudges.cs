using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YourTime
{
    public partial class MainForm : Form
    {
        // ---------------------------------------------------------------- refresh & nudges
        void RefreshAll()
        {
            if (!Visible && WindowState == FormWindowState.Minimized) return;
            if (cur == 0) RefreshDash(); else if (cur == 1) sList.SetItems(SchedItems(true)); else if (cur == 2) RefreshHist();
        }

        void SlowTick()
        {
            if (Visible && (cur == 0 || cur == 1)) RefreshAll();
            if (!st.Nudges || tr.Paused) return;
            DateTime now = DateTime.Now;
            foreach (Schedule s in st.Schedules)
            {
                if (!s.On) continue;
                DateTime a, b; if (!Sched.Instance(s, now, out a, out b)) continue;
                string key = s.Id + "|" + a.ToString("yyyyMMddHHmm"); if (nudged.Contains(key)) continue;
                double used = st.Overlap(a, now);
                if (s.Kind == 1 && used >= 120 && tr.Cur != null)
                { nudged.Add(key); tray.ShowBalloonTip(5000, s.Name, S.L("هذا وقت راحة. ما رأيك بأخذ استراحة من الشاشة؟", "It is your rest time. How about a break from the screen?"), ToolTipIcon.Info); }
                else if (s.Kind == 0 && s.Limit > 0 && used >= s.Limit * 60)
                { nudged.Add(key); tray.ShowBalloonTip(5000, s.Name, S.L("بلغت حدّك لهذا الجدول (", "You reached this schedule's limit (") + S.Dur(s.Limit * 60) + S.L("). الاستمرار قرارك.", "). Continuing is your call."), ToolTipIcon.Info); }
            }
        }
    }
}
