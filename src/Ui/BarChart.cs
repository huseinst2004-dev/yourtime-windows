using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    public class BarChart : Canvas
    {
        public double[] Values = new double[0]; public string[] Labels = new string[0]; public int Selected = -1; public int LabelEvery = 1;
        public Color Bar = Th.Accent;
        public event Action<int> BarClicked;
        int hover = -1;

        Rectangle Plot() { return new Rectangle(54, 14, Width - 70, Height - 14 - 30); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Th.Bg);
            Th.Fill(g, new Rectangle(0, 0, Width - 1, Height - 1), Th.Panel, 12);
            Rectangle p = Plot(); int n = Values.Length; if (n == 0) return;
            double max = 0; foreach (double v in Values) if (v > max) max = v;
            double step = max <= 600 ? 600 : max <= 1800 ? 1800 : max <= 3600 ? 3600 : Math.Ceiling(max / 3600.0 / 4) * 3600 * 1.0;
            double top = Math.Max(step, Math.Ceiling(max / step) * step); if (top / step > 6) { step = top / 4; }
            for (double v = 0; v <= top + 0.1; v += step)
            {
                int y = p.Bottom - (int)(p.Height * (v / top));
                using (Pen pen = new Pen(Th.Line)) g.DrawLine(pen, p.X, y, p.Right, y);
                TextRenderer.DrawText(g, v == 0 ? "0" : S.Dur(v), Th.FS, new Rectangle(0, y - 9, 50, 18), Th.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            float slot = p.Width / (float)n; float bw = Math.Max(3f, slot * 0.62f);
            for (int i = 0; i < n; i++)
            {
                float hgt = (float)(p.Height * (Values[i] / top)); if (Values[i] > 0 && hgt < 2) hgt = 2;
                RectangleF r = new RectangleF(p.X + i * slot + (slot - bw) / 2, p.Bottom - hgt, bw, hgt);
                Color c = (i == Selected) ? Th.Warn : (i == hover ? Color.FromArgb(120, 240, 225) : Bar);
                if (hgt > 0) using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, r);
                if (i % LabelEvery == 0 && i < Labels.Length)
                    TextRenderer.DrawText(g, Labels[i], Th.FS, new Rectangle((int)(p.X + i * slot - 10), p.Bottom + 4, (int)slot + 20, 20), Th.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
            }
            if (hover >= 0 && hover < n)
            {
                string t = (hover < Labels.Length ? Labels[hover] + ": " : "") + S.Dur(Values[hover]);
                Size sz = TextRenderer.MeasureText(t, Th.FS);
                int tx = Math.Min(Math.Max(p.X, (int)(p.X + hover * slot + slot / 2 - sz.Width / 2)), Width - sz.Width - 14);
                Th.Fill(g, new Rectangle(tx - 6, 2, sz.Width + 12, 24), Th.Card, 6);
                TextRenderer.DrawText(g, t, Th.FS, new Rectangle(tx, 3, sz.Width + 4, 22), Th.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        int Hit(Point pt)
        {
            Rectangle p = Plot(); int n = Values.Length; if (n == 0 || pt.X < p.X || pt.X > p.Right) return -1;
            int i = (int)((pt.X - p.X) / (p.Width / (float)n)); return i >= 0 && i < n ? i : -1;
        }
        protected override void OnMouseMove(MouseEventArgs e) { int h = Hit(e.Location); if (h != hover) { hover = h; Invalidate(); } Cursor = h >= 0 ? Cursors.Hand : Cursors.Default; }
        protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); }
        protected override void OnMouseClick(MouseEventArgs e) { int h = Hit(e.Location); if (h >= 0 && BarClicked != null) BarClicked(h); }
    }
}
