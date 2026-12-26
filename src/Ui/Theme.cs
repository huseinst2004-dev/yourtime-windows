using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    public static class Th
    {
        public static Color Bg = Color.FromArgb(15, 22, 32), Panel = Color.FromArgb(22, 32, 45), Card = Color.FromArgb(27, 40, 56),
            Line = Color.FromArgb(40, 56, 76), Text = Color.FromArgb(230, 237, 243), Muted = Color.FromArgb(143, 163, 184),
            Accent = Color.FromArgb(45, 212, 191), Active = Color.FromArgb(52, 211, 153), Rest = Color.FromArgb(139, 124, 246),
            Warn = Color.FromArgb(245, 158, 11), Bad = Color.FromArgb(239, 68, 68);
        public static Font F = new Font("Segoe UI", 10f), FB = new Font("Segoe UI Semibold", 10f), FS = new Font("Segoe UI", 9f),
            FBig = new Font("Segoe UI Semibold", 22f), FH = new Font("Segoe UI Semibold", 18f), FT = new Font("Segoe UI Semibold", 12f),
            Icon = new Font("Segoe MDL2 Assets", 14f);

        public static GraphicsPath Round(Rectangle r, int rad)
        {
            GraphicsPath p = new GraphicsPath(); int d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }

        public static void Fill(Graphics g, Rectangle r, Color c, int rad)
        {
            using (GraphicsPath p = Round(r, rad)) using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
        }

        /// <summary>align: 0 = start of reading direction, 1 = end, 2 = center.</summary>
        public static void Txt(Graphics g, string s, Font f, Color c, Rectangle r, int align)
        {
            TextFormatFlags fl = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            bool right = (align == 0 && S.Rtl) || (align == 1 && !S.Rtl);
            if (align == 2) fl |= TextFormatFlags.HorizontalCenter; else if (right) fl |= TextFormatFlags.Right;
            if (S.Rtl) fl |= TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(g, s, f, r, c, fl);
        }

        public static Rectangle M(int width, int x, int y, int w, int h)
        {
            return S.Rtl ? new Rectangle(width - x - w, y, w, h) : new Rectangle(x, y, w, h);
        }
    }
}
