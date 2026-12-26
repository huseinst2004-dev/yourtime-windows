using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    public class SchedItem { public int Id; public string Name, Detail, Status; public int Kind; public bool On; public Color StatusColor = Th.Muted; }

    public class SchedRows : Canvas
    {
        public List<SchedItem> Items = new List<SchedItem>(); public int SelectedId = -1; public string Empty = "";
        public event Action<int> Toggled, Chosen, Opened;
        const int RH = 62;
        public void SetItems(List<SchedItem> it) { Items = it; Height = Math.Max(1, it.Count) * RH + 6; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Th.Bg);
            if (Items.Count == 0) { Th.Txt(g, Empty, Th.F, Th.Muted, new Rectangle(8, 0, Width - 16, RH), 0); return; }
            for (int i = 0; i < Items.Count; i++)
            {
                SchedItem s = Items[i]; int y = i * RH + 3;
                Th.Fill(g, new Rectangle(0, y, Width - 1, RH - 6), s.Id == SelectedId ? Color.FromArgb(34, 56, 74) : Th.Panel, 10);
                Color k = s.Kind == 0 ? Th.Active : Th.Rest;
                Rectangle sw = Th.M(Width, 14, y + 17, 40, 22);
                Th.Fill(g, sw, s.On ? k : Th.Line, 11);
                g.FillEllipse(Brushes.White, s.On == S.Rtl ? sw.X + 3 : sw.Right - 19, sw.Y + 3, 16, 16);
                Th.Fill(g, Th.M(Width, 68, y + 12, 5, RH - 30), k, 2);
                Th.Txt(g, s.Name, Th.FB, s.On ? Th.Text : Th.Muted, Th.M(Width, 82, y + 6, Width - 270, 24), 0);
                Th.Txt(g, s.Detail, Th.FS, Th.Muted, Th.M(Width, 82, y + 28, Width - 270, 22), 0);
                Th.Txt(g, s.Status, Th.FS, s.StatusColor, Th.M(Width, Width - 180, y + 12, 168, 26), 1);
            }
        }

        int Hit(MouseEventArgs e) { int i = (e.Y - 3) / RH; return (i >= 0 && i < Items.Count) ? i : -1; }
        protected override void OnMouseClick(MouseEventArgs e)
        {
            int i = Hit(e); if (i < 0) return;
            Rectangle sw = Th.M(Width, 14, i * RH + 20, 40, 22);
            if (sw.Contains(e.Location)) { if (Toggled != null) Toggled(Items[i].Id); }
            else { SelectedId = Items[i].Id; Invalidate(); if (Chosen != null) Chosen(Items[i].Id); }
        }
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            int i = Hit(e); if (i >= 0 && Opened != null) Opened(Items[i].Id);
        }
        protected override void OnMouseMove(MouseEventArgs e) { Cursor = Hit(e) >= 0 ? Cursors.Hand : Cursors.Default; }
    }
}
