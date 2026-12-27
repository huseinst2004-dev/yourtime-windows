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
            string dataDir = null;
            foreach (string a in args) if (a.StartsWith("--data=")) dataDir = a.Substring(7);
            if (Array.IndexOf(args, "--uninstall") >= 0)
            {
                // Started from Apps & features: no window, just the question, then removal.
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                int silent = Array.IndexOf(args, "--silent") < 0 ? 0 : (Array.IndexOf(args, "--wipe") >= 0 ? 2 : 1);
                Uninstaller.Run(new Store(dataDir), null, silent);
                return;
            }
            // A custom data folder gets its own lock so it can run next to the normal instance.
            string lockName = "YourTimeOnline.Windows.SingleInstance" + (dataDir == null ? "" : "." + System.IO.Path.GetFullPath(dataDir).ToLowerInvariant().GetHashCode());
            using (Mutex m = new Mutex(true, lockName, out created))
            {
                if (!created) return; // already running (it lives in the tray)
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                foreach (string a in args) if (a.StartsWith("--page=")) int.TryParse(a.Substring(7), out MainForm.StartPage);
                foreach (string a in args) if (a.StartsWith("--shot=")) MainForm.ShotPath = a.Substring(7);
                MainForm.SelfTest = Array.IndexOf(args, "--selftest") >= 0;
                Store st = new Store(dataDir);
                if (dataDir == null && st.Listed && !MainForm.SelfTest && MainForm.ShotPath == null) Uninstaller.SetListed(true); // keeps the path in Apps & features current
                bool hidden = Array.IndexOf(args, "--tray") >= 0;
                Application.Run(new MainForm(st, hidden));
            }
        }
    }
}
