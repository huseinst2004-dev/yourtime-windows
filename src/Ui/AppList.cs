using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    public class AppRow { public string Key, Name; public double Sec; }

    public class AppList : Canvas
    {
        public List<AppRow> Rows = new List<AppRow>(); public string Selected; public string Empty = "";
        public event Action<string> RowClicked;
        const int RH = 40;
        public void SetRows(List<AppRow> r) { Rows = r; Height = Math.Max(1, r.Count) * RH + 6; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Th.Bg);
            if (Rows.Count == 0) { Th.Txt(g, Empty, Th.F, Th.Muted, new Rectangle(8, 0, Width - 16, RH), 0); return; }
            double max = 1; foreach (AppRow r in Rows) if (r.Sec > max) max = r.Sec;
            for (int i = 0; i < Rows.Count; i++)
            {
                AppRow r = Rows[i]; int y = i * RH + 3;
                bool sel = r.Key == Selected;
                Th.Fill(g, new Rectangle(0, y, Width - 1, RH - 4), sel ? Color.FromArgb(34, 56, 74) : Th.Panel, 8);
                Th.Txt(g, r.Name, sel ? Th.FB : Th.F, Th.Text, Th.M(Width, 12, y, Width - 150, 24), 0);
                Th.Txt(g, S.Dur(r.Sec), Th.FS, Th.Muted, Th.M(Width, Width - 130, y, 118, 24), 1);
                int bw = Width - 24; int fw = (int)(bw * (r.Sec / max)); if (fw < 3) fw = 3;
                Th.Fill(g, Th.M(Width, 12, y + 25, bw, 4), Th.Line, 2);
                Th.Fill(g, Th.M(Width, 12, y + 25, fw, 4), Th.Accent, 2);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int i = (e.Y - 3) / RH;
            if (i >= 0 && i < Rows.Count && RowClicked != null) RowClicked(Rows[i].Key);
        }
        protected override void OnMouseMove(MouseEventArgs e) { Cursor = Rows.Count > 0 ? Cursors.Hand : Cursors.Default; }
    }
}
