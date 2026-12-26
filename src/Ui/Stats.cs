using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    public class Stat { public string Title, Value, Sub; public Color SubColor = Th.Muted; }

    public class Stats : Canvas
    {
        public Stat[] Cards = new Stat[0];
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Th.Bg);
            if (Cards.Length == 0) return;
            int gap = 12, w = (Width - gap * (Cards.Length - 1)) / Cards.Length;
            for (int i = 0; i < Cards.Length; i++)
            {
                Rectangle r = Th.M(Width, i * (w + gap), 0, w, Height - 8);
                Th.Fill(g, r, Th.Panel, 12);
                Th.Txt(g, Cards[i].Title, Th.FS, Th.Muted, new Rectangle(r.X + 16, r.Y + 10, r.Width - 32, 22), 0);
                Th.Txt(g, Cards[i].Value, Th.FBig, Th.Text, new Rectangle(r.X + 16, r.Y + 32, r.Width - 32, 44), 0);
                Th.Txt(g, Cards[i].Sub, Th.FS, Cards[i].SubColor, new Rectangle(r.X + 16, r.Y + 76, r.Width - 32, 22), 0);
            }
        }
    }
}
