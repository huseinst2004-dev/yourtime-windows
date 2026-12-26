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
        // ---------------------------------------------------------------- history
        Panel PageHist()
        {
            Panel p = Page();
            Label h = Lbl(S.L("السجل", "History"), Th.FH, Th.Text, 44);
            FlowLayoutPanel bar = new FlowLayoutPanel(); bar.Height = 48; bar.WrapContents = false; bar.BackColor = Th.Bg;
            string[] mn = { S.L("يوم", "Day"), S.L("أسبوع", "Week"), S.L("شهر", "Month") };
            for (int i = 0; i < 3; i++) { int m = i; hModeBtn[i] = Btn(mn[i], delegate { hMode = m; hApp = null; RefreshHist(); }, false); bar.Controls.Add(hModeBtn[i]); }
            bar.Controls.Add(Btn(S.L("السابق", "Prev"), delegate { Step(-1); }, false));
            bar.Controls.Add(Btn(S.L("التالي", "Next"), delegate { Step(1); }, false));
            bar.Controls.Add(Btn(S.L("اليوم", "Today"), delegate { hAnchor = DateTime.Today; RefreshHist(); }, false));
            hRange = Lbl("", Th.FT, Th.Text, 32); hSum = Lbl("", Th.FS, Th.Muted, 30);
            hChart = new BarChart(); hChart.Height = 290;
            hChart.BarClicked += delegate(int i) { HistClick(i); };
            hApps = new AppList(); hApps.Empty = S.L("لا بيانات في هذه الفترة", "No data in this period");
            hApps.RowClicked += delegate(string k) { hApp = (hApp == k) ? null : k; RefreshHist(); };
            Stack(p, h, bar, hRange, hSum, hChart, Gap(14), Lbl(S.L("التطبيقات (اضغط تطبيقاً لتصفية الرسم)", "Apps (click one to filter the chart)"), Th.FT, Th.Text, 36), hApps);
            return p;
        }

        void Step(int dir)
        {
            if (hMode == 0) hAnchor = hAnchor.AddDays(dir); else if (hMode == 1) hAnchor = hAnchor.AddDays(7 * dir); else hAnchor = hAnchor.AddMonths(dir);
            if (hAnchor > DateTime.Today) hAnchor = DateTime.Today; RefreshHist();
        }

        void HistClick(int i)
        {
            if (hMode == 0) return;
            DateTime from = HistFrom(); hAnchor = from.AddDays(i); hMode = 0; RefreshHist();
        }

        DateTime HistFrom()
        {
            if (hMode == 1) return hAnchor.Date.AddDays(-6);
            return new DateTime(hAnchor.Year, hAnchor.Month, 1);
        }

        void RefreshHist()
        {
            for (int i = 0; i < 3; i++) { hModeBtn[i].BackColor = (i == hMode) ? Th.Accent : Th.Card; hModeBtn[i].ForeColor = (i == hMode) ? Color.FromArgb(8, 24, 28) : Th.Text; }
            DateTime from; int n; double[] v; string[] lab;
            if (hMode == 0)
            {
                from = hAnchor.Date; n = 1; v = st.Hourly(from, hApp); lab = new string[24]; for (int i = 0; i < 24; i++) lab[i] = i.ToString("00"); hChart.LabelEvery = 2;
                hRange.Text = S.Day(from.DayOfWeek) + " " + from.ToString("yyyy-MM-dd");
            }
            else
            {
                from = HistFrom(); n = hMode == 1 ? 7 : DateTime.DaysInMonth(from.Year, from.Month);
                v = st.DailyTotals(from, n, hApp); lab = new string[n];
                for (int i = 0; i < n; i++) lab[i] = hMode == 1 ? S.Day(from.AddDays(i).DayOfWeek) : (i + 1).ToString();
                hChart.LabelEvery = hMode == 1 ? 1 : 2;
                hRange.Text = from.ToString("yyyy-MM-dd") + "  →  " + from.AddDays(n - 1).ToString("yyyy-MM-dd");
            }
            double tot = 0; foreach (double d in v) tot += d;
            hSum.Text = S.L("المجموع: ", "Total: ") + S.Dur(tot) + (n > 1 ? "   ·   " + S.L("المتوسط اليومي: ", "Daily average: ") + S.Dur(tot / n) : "")
                + (hApp != null ? "   ·   " + S.L("تصفية: ", "Filter: ") + st.Display(hApp) : "") + (hMode > 0 ? "   ·   " + S.L("اضغط عموداً لفتح اليوم", "click a bar to open the day") : "");
            hChart.Values = v; hChart.Labels = lab; hChart.Selected = -1; hChart.Bar = hApp != null ? Th.Warn : Th.Accent; hChart.Invalidate();
            hApps.Selected = hApp; hApps.SetRows(TopApps(st.Apps(from, n), 30));
        }
    }
}
