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
        public static int StartPage; public static string ShotPath; public static bool SelfTest; Store st; Tracker tr; NotifyIcon tray; Timer tick, slow;
        Panel content, side; NavBtn[] nav = new NavBtn[4]; Panel[] pages = new Panel[4]; int cur;
        bool reallyExit;
        // dashboard
        Label dHead, dSub; Stats dStats; Timeline dLine; AppList dApps; SchedRows dScheds;
        // schedules
        SchedRows sList;
        // history
        BarChart hChart; AppList hApps; Label hSum, hRange; int hMode; DateTime hAnchor = DateTime.Today; string hApp;
        Button[] hModeBtn = new Button[3];
        readonly HashSet<string> nudged = new HashSet<string>();

        public MainForm(Store store, bool startHidden)
        {
            st = store; tr = new Tracker(st);
            Text = "YourTime Online"; Rectangle wa = Screen.PrimaryScreen.WorkingArea; Width = Math.Min(1120, wa.Width - 40); Height = Math.Min(740, wa.Height - 40); MinimumSize = new Size(Math.Min(940, wa.Width - 40), Math.Min(620, wa.Height - 40));
            StartPosition = FormStartPosition.CenterScreen; Font = Th.F; BackColor = Th.Bg; ForeColor = Th.Text; DoubleBuffered = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            tray = new NotifyIcon(); tray.Icon = Icon; tray.Visible = true; tray.Text = "YourTime Online";
            tray.DoubleClick += delegate { ShowMain(); };
            tick = new Timer(); tick.Interval = 1000; tick.Tick += delegate { tr.Tick(); };
            slow = new Timer(); slow.Interval = 5000; slow.Tick += delegate { SlowTick(); };
            cur = StartPage; Build();
            tick.Start(); slow.Start();
            if (startHidden) { ShowInTaskbar = false; WindowState = FormWindowState.Minimized; }
            if (ShotPath != null) Shown += delegate
            {
                Timer sh = new Timer(); sh.Interval = 1800; sh.Tick += delegate
                {
                    sh.Stop(); using (Bitmap bm = new Bitmap(Width, Height)) { DrawToBitmap(bm, new Rectangle(0, 0, Width, Height)); bm.Save(ShotPath); }
                    Quit();
                }; sh.Start();
            };
            if (SelfTest) Shown += delegate
            {
                Timer t1 = new Timer(); t1.Interval = 1200; t1.Tick += delegate
                {
                    t1.Stop();
                    Timer t2 = new Timer(); t2.Interval = 800; t2.Tick += delegate
                    {
                        t2.Stop(); Form d = null; foreach (Form f in Application.OpenForms) if (f != this) d = f;
                        if (d == null) { File.WriteAllText(Path.Combine(st.Dir, "selftest.txt"), "NO DIALOG"); return; }
                        TextBox tb = null; Button save = null;
                        foreach (Control c in d.Controls[0].Controls) { }
                        Stack<Control> q = new Stack<Control>(); q.Push(d);
                        while (q.Count > 0) { Control c = q.Pop(); if (c is TextBox && tb == null) tb = (TextBox)c; if (c is Button && (((Button)c).Text == "Save" || ((Button)c).Text == "حفظ")) save = (Button)c; foreach (Control k in c.Controls) q.Push(k); }
                        tb.Text = "Test"; save.PerformClick();
                    }; t2.Start();
                    EditSched(null);
                    AddPreset("P", 1, 0x7F, 1380, 420, 0); SlowTick(); RefreshAll();
                    File.WriteAllText(Path.Combine(st.Dir, "selftest.txt"), "OK schedules=" + st.Schedules.Count);
                    Quit();
                }; t1.Start();
            };
            Shown += delegate { pages[cur].AutoScrollPosition = new Point(0, 0); if (startHidden) Hide(); else if (!st.Onboarded) Onboard(); };
        }

        void ShowMain()
        {
            Show(); ShowInTaskbar = true; WindowState = FormWindowState.Normal; Activate(); RefreshAll();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!reallyExit && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; Hide();
                tray.ShowBalloonTip(2500, "YourTime Online", S.L("يعمل في الخلفية. للإنهاء: أيقونة الأسفل ← خروج", "Running in the background. To quit: tray icon > Exit"), ToolTipIcon.Info);
                return;
            }
            tr.Stop(); tray.Visible = false; base.OnFormClosing(e);
        }

        void Quit() { reallyExit = true; Close(); Application.Exit(); }

        // ---------------------------------------------------------------- build
        void Build()
        {
            SuspendLayout();
            Controls.Clear(); RightToLeft = S.Rtl ? RightToLeft.Yes : RightToLeft.No; RightToLeftLayout = S.Rtl;
            side = new Panel(); side.Dock = DockStyle.Left; side.Width = 214; side.BackColor = Th.Panel;
            Label logo = new Label(); logo.Text = "YourTime"; logo.Font = Th.FH; logo.ForeColor = Th.Accent; logo.Dock = DockStyle.Top; logo.Height = 62;
            logo.TextAlign = ContentAlignment.MiddleCenter; logo.RightToLeft = RightToLeft.No;
            Label foot = new Label(); foot.Text = S.L("بلا إنترنت · البيانات على جهازك فقط", "No internet · your data stays here"); foot.Font = Th.FS; foot.ForeColor = Th.Muted;
            foot.Dock = DockStyle.Bottom; foot.Height = 54; foot.TextAlign = ContentAlignment.MiddleCenter;
            string[] caps = { S.L("اليوم", "Today"), S.L("الجداول", "Schedules"), S.L("السجل", "History"), S.L("الإعدادات", "Settings") };
            string[] gl = { "", "", "", "" };
            for (int i = 3; i >= 0; i--)
            {
                int idx = i; NavBtn b = new NavBtn(); b.Glyph = gl[i]; b.Caption = caps[i]; b.Dock = DockStyle.Top; b.Click += delegate { Go(idx); };
                nav[i] = b; side.Controls.Add(b);
            }
            side.Controls.Add(foot); side.Controls.Add(logo);
            content = new Panel(); content.Dock = DockStyle.Fill; content.BackColor = Th.Bg;
            pages[0] = PageDash(); pages[1] = PageSched(); pages[2] = PageHist(); pages[3] = PageSettings();
            foreach (Panel p in pages) { p.Dock = DockStyle.Fill; p.Visible = false; content.Controls.Add(p); }
            Controls.Add(content); Controls.Add(side);
            ResumeLayout(true);
            BuildTrayMenu();
            Go(cur);
        }

        void BuildTrayMenu()
        {
            ContextMenuStrip m = new ContextMenuStrip();
            m.Items.Add(S.L("فتح", "Open"), null, delegate { ShowMain(); });
            ToolStripMenuItem pause = new ToolStripMenuItem(tr.Paused ? S.L("استئناف التتبع", "Resume tracking") : S.L("إيقاف التتبع مؤقتاً", "Pause tracking"));
            pause.Click += delegate { tr.Paused = !tr.Paused; BuildTrayMenu(); RefreshAll(); };
            m.Items.Add(pause);
            m.Items.Add("-");
            m.Items.Add(S.L("خروج", "Exit"), null, delegate { Quit(); });
            tray.ContextMenuStrip = m;
        }

        void Go(int i)
        {
            cur = i; pages[i].AutoScrollPosition = new Point(0, 0);
            for (int k = 0; k < 4; k++) { pages[k].Visible = (k == i); nav[k].On = (k == i); nav[k].Invalidate(); }
            RefreshAll();
            int pg = i; Timer once = new Timer(); once.Interval = 200; once.Tick += delegate { once.Stop(); once.Dispose(); pages[pg].AutoScrollPosition = new Point(0, 0); }; once.Start();
        }

        static Label Lbl(string t, Font f, Color c, int h)
        {
            Label l = new Label(); l.Text = t; l.Font = f; l.ForeColor = c; l.Height = h; l.Dock = DockStyle.Top; l.TextAlign = ContentAlignment.MiddleLeft; l.AutoSize = false;
            l.UseMnemonic = false; // otherwise "Settings & privacy" loses its ampersand
            return l;
        }

        static Button Btn(string t, EventHandler click, bool primary)
        {
            Button b = new Button(); b.Text = t; b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.Cursor = Cursors.Hand;
            b.BackColor = primary ? Th.Accent : Th.Card; b.ForeColor = primary ? Color.FromArgb(8, 24, 28) : Th.Text; b.Font = Th.FB;
            b.AutoSize = true; b.AutoSizeMode = AutoSizeMode.GrowAndShrink; b.Padding = new Padding(10, 4, 10, 4); b.Height = 36; b.Margin = new Padding(0, 0, 8, 0);
            b.Click += click; return b;
        }

        static Panel Page() { Panel p = new Panel(); p.AutoScroll = true; p.Padding = new Padding(26, 20, 26, 20); p.BackColor = Th.Bg; return p; }

        /// <summary>Docks items top to bottom (adds in reverse so the first item ends on top).</summary>
        static void Stack(Panel p, params Control[] items)
        {
            for (int i = items.Length - 1; i >= 0; i--) { items[i].Dock = DockStyle.Top; p.Controls.Add(items[i]); }
        }

        static Control Gap(int h) { Panel g = new Panel(); g.Height = h; g.BackColor = Th.Bg; return g; }

    }
}
