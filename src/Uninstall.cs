using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YourTime
{
    // The program is a single portable .exe, so it removes itself: start-with-Windows entry,
    // its line in "Apps & features", optionally the usage data, and finally the .exe.
    static class Uninstaller
    {
        public const string Version = "0.2.0";
        const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\YourTimeOnline";
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        static readonly string[] DataFiles = { "sessions.csv", "settings.txt", "schedules.txt", "names.txt" };

        // Adds or removes the entry that Windows shows in Settings > Apps and in Control Panel.
        public static void SetListed(bool on)
        {
            try
            {
                if (on)
                {
                    using (RegistryKey k = Registry.CurrentUser.CreateSubKey(UninstallKey))
                    {
                        string exe = Application.ExecutablePath;
                        k.SetValue("DisplayName", "YourTime Online");
                        k.SetValue("DisplayVersion", Version);
                        k.SetValue("Publisher", "huseinst2004-dev");
                        k.SetValue("DisplayIcon", exe);
                        k.SetValue("InstallLocation", Path.GetDirectoryName(exe));
                        k.SetValue("UninstallString", "\"" + exe + "\" --uninstall");
                        k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                        k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                    }
                }
                else
                {
                    // Only if the entry belongs to this very file (another copy may own it).
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(UninstallKey))
                    {
                        if (k == null || !Mine(k.GetValue("UninstallString")) && !Mine(k.GetValue("DisplayIcon"))) return;
                    }
                    Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, false);
                }
            }
            catch { }
        }

        static bool Mine(object registryValue)
        {
            string s = registryValue as string;
            return s != null && s.IndexOf(Application.ExecutablePath, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void RemoveAutostart()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey, true))
                { if (k != null && Mine(k.GetValue("YourTimeOnline"))) k.DeleteValue("YourTimeOnline", false); }
            }
            catch { }
        }

        // Asks, then removes. Returns true when the caller must exit right away.
        // silent: 0 = ask, 1 = no question and keep the data, 2 = no question and delete the data too.
        public static bool Run(Store st, IWin32Window owner, int silent)
        {
            MessageBoxOptions rtl = S.Rtl ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0;
            DialogResult r = silent != 0 ? (silent == 2 ? DialogResult.Yes : DialogResult.No) : MessageBox.Show(owner, S.L(
                "إزالة YourTime من هذا الجهاز؟\n\nنعم: يُحذف البرنامج مع بيانات استخدامك.\nلا: يُحذف البرنامج وتبقى بياناتك.\nإلغاء: لا شيء يتغير.\n\nملفات التصدير التي حفظتها لا تُمسّ.",
                "Remove YourTime from this PC?\n\nYes: remove the program and your usage data.\nNo: remove the program and keep your data.\nCancel: nothing changes.\n\nFiles you exported are not touched."),
                "YourTime", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button3, rtl);
            if (r == DialogResult.Cancel) return false;
            bool wipe = r == DialogResult.Yes;

            RemoveAutostart();
            SetListed(false);
            int me = Process.GetCurrentProcess().Id;
            foreach (Process p in Process.GetProcessesByName("YourTime"))
            {
                if (p.Id == me) continue;
                try
                {
                    // Only other instances of this same file; a copy elsewhere is left alone.
                    if (!string.Equals(p.MainModule.FileName, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase)) continue;
                    p.Kill(); p.WaitForExit(3000);
                }
                catch { }
            }

            // The files are deleted by a helper after this process has exited, so nothing is locked
            // and nothing we write while closing can bring them back.
            StringBuilder cmd = new StringBuilder("/c ping 127.0.0.1 -n 3 >nul & del /f /q \"" + Application.ExecutablePath + "\"");
            if (wipe)
            {
                foreach (string f in DataFiles) cmd.Append(" & del /f /q \"" + Path.Combine(st.Dir, f) + "\"");
                cmd.Append(" & rmdir \"" + st.Dir + "\""); // only succeeds when the folder is empty
            }
            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", cmd.ToString());
            psi.CreateNoWindow = true; psi.UseShellExecute = false; psi.WindowStyle = ProcessWindowStyle.Hidden;
            try { Process.Start(psi); } catch { }
            return true;
        }
    }
}
