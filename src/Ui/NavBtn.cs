using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    public class NavBtn : Canvas
    {
        public string Glyph = "", Caption = ""; public bool On; bool hot;
        public NavBtn() { BackColor = Th.Panel; Cursor = Cursors.Hand; Height = 46; }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Th.Panel);
            Rectangle r = new Rectangle(8, 3, Width - 16, Height - 6);
            if (On || hot) Th.Fill(g, r, On ? Color.FromArgb(34, 56, 74) : Th.Card, 10);
            Th.Txt(g, Glyph, Th.Icon, On ? Th.Accent : Th.Muted, Th.M(Width, 22, 0, 30, Height), 2);
            Th.Txt(g, Caption, Th.F, On ? Th.Text : Th.Muted, Th.M(Width, 62, 0, Width - 76, Height), 0);
        }
        protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { hot = false; Invalidate(); }
    }
}
