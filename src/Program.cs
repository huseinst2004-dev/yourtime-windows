using System;
using System.Threading;
using System.Windows.Forms;

namespace YourTime
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            bool created;
            using (Mutex m = new Mutex(true, "YourTimeOnline.Windows.SingleInstance", out created))
            {
                if (!created) return; // already running (it lives in the tray)
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                foreach (string a in args) if (a.StartsWith("--page=")) int.TryParse(a.Substring(7), out MainForm.StartPage);
                foreach (string a in args) if (a.StartsWith("--shot=")) MainForm.ShotPath = a.Substring(7);
                MainForm.SelfTest = Array.IndexOf(args, "--selftest") >= 0;
                Store st = new Store();
                bool hidden = Array.IndexOf(args, "--tray") >= 0;
                Application.Run(new MainForm(st, hidden));
            }
        }
    }
}
