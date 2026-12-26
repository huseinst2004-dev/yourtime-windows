using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    /// <summary>24-hour bar: schedule windows as tinted bands, real use drawn on top.</summary>
    public class Timeline : Canvas
    {
        public List<int[]> Active = new List<int[]>(), Rest = new List<int[]>(), Use = new List<int[]>();
        public int NowMin = -1;
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Th.Bg);
            Th.Fill(g, new Rectangle(0, 0, Width - 1, Height - 6), Th.Panel, 12);
            int x0 = 16, w = Width - 32, y = 34, h = 34;
            Th.Txt(g, S.L("خط اليوم", "Day line"), Th.FS, Th.Muted, new Rectangle(16, 6, Width - 32, 24), 0);
            Th.Fill(g, new Rectangle(x0, y, w, h), Th.Card, 6);
            Region old = g.Clip; using (GraphicsPath p = Th.Round(new Rectangle(x0, y, w, h), 6)) g.SetClip(p, CombineMode.Intersect);
            foreach (int[] a in Active) using (SolidBrush b = new SolidBrush(Color.FromArgb(70, Th.Active))) g.FillRectangle(b, x0 + a[0] * w / 1440f, y, (a[1] - a[0]) * w / 1440f, h);
            foreach (int[] a in Rest) using (SolidBrush b = new SolidBrush(Color.FromArgb(70, Th.Rest))) g.FillRectangle(b, x0 + a[0] * w / 1440f, y, (a[1] - a[0]) * w / 1440f, h);
            foreach (int[] u in Use) using (SolidBrush b = new SolidBrush(Th.Accent)) g.FillRectangle(b, x0 + u[0] * w / 1440f, y + 6, Math.Max(2f, (u[1] - u[0]) * w / 1440f), h - 12);
            g.Clip = old;
            if (NowMin >= 0) using (Pen p = new Pen(Th.Warn, 2f)) g.DrawLine(p, x0 + NowMin * w / 1440f, y - 4, x0 + NowMin * w / 1440f, y + h + 4);
            for (int hr = 0; hr <= 24; hr += 3)
                Th.Txt(g, hr.ToString("00"), Th.FS, Th.Muted, new Rectangle(x0 + hr * w / 24 - 14, y + h + 4, 28, 18), 2);
            // legend
            string[] names = { S.L("نشاط", "Active"), S.L("راحة", "Rest"), S.L("استخدامك", "Your use") };
            Color[] cols = { Th.Active, Th.Rest, Th.Accent };
            // (legend drawn on the right of the title row to keep the bar clear)
            int px = S.Rtl ? 16 : Width - 16;
            for (int i = 2; i >= 0; i--)
            {
                int tw = TextRenderer.MeasureText(names[i], Th.FS).Width + 4;
                int tx = S.Rtl ? px + 16 : px - tw;
                Th.Txt(g, names[i], Th.FS, Th.Muted, new Rectangle(tx, 6, tw, 24), 2);
                using (SolidBrush b = new SolidBrush(cols[i])) g.FillEllipse(b, S.Rtl ? px : px - tw - 14, 14, 9, 9);
                px = S.Rtl ? tx + tw + 14 : px - tw - 30;
            }
        }
    }
}
