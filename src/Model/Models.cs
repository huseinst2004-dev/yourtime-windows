using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace YourTime
{
    public class Sess { public long S, E; public string App; }

    public class Schedule
    {
        public int Id; public string Name = ""; public int Kind; // 0 = active hours, 1 = rest (idle) hours
        public int Days = 0x7F; public int Start = 540, End = 1020, Limit; public bool On = true;
    }
}
