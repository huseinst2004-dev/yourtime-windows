using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourTime
{
    public class Canvas : Control
    {
        public Canvas() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Th.Bg; }
    }
}
