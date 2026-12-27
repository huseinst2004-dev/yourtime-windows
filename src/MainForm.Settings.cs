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
        // ---------------------------------------------------------------- settings
        Panel PageSettings()
        {
            Panel p = Page();
            Label h = Lbl(S.L("الإعدادات والخصوصية", "Settings & privacy"), Th.FH, Th.Text, 44);
            Label priv = Lbl(S.L("لا يتصل البرنامج بالإنترنت أبداً. يسجّل اسم البرنامج الذي تعمل عليه ومدة استخدامه فقط، ولا يقرأ عناوين النوافذ ولا ما تكتب. كل شيء محفوظ في مجلد على جهازك.",
                "This app never connects to the internet. It records only which program you use and for how long - no window titles, no keystrokes. Everything stays in a folder on this PC."), Th.FS, Th.Muted, 52);
            priv.TextAlign = ContentAlignment.TopLeft;
            ComboBox lang = Combo(new string[] { "العربية", "English" }, S.Lang == "ar" ? 0 : 1);
            lang.SelectedIndexChanged += delegate { string n = lang.SelectedIndex == 0 ? "ar" : "en"; if (n != S.Lang) { S.Lang = n; st.SaveSettings(); Build(); } };
            int[] idleV = { 2, 5, 10, 15, 30 }; string[] idleT = new string[5]; for (int i = 0; i < 5; i++) idleT[i] = idleV[i] + " " + S.L("دقيقة", "min");
            ComboBox idle = Combo(idleT, Math.Max(0, Array.IndexOf(idleV, st.IdleMin)));
            idle.SelectedIndexChanged += delegate { st.IdleMin = idleV[idle.SelectedIndex]; st.SaveSettings(); };
            int[] keepV = { 30, 90, 365 }; string[] keepT = { S.L("30 يوماً", "30 days"), S.L("90 يوماً", "90 days"), S.L("سنة", "1 year") };
            ComboBox keep = Combo(keepT, Math.Max(0, Array.IndexOf(keepV, st.Retention)));
            keep.SelectedIndexChanged += delegate { st.Retention = keepV[keep.SelectedIndex]; st.SaveSettings(); };
            CheckBox nud = Chk(S.L("تنبيهات لطيفة (مرة يومياً لكل جدول)", "Gentle nudges (once a day per schedule)"), st.Nudges);
            nud.CheckedChanged += delegate { st.Nudges = nud.Checked; st.SaveSettings(); };
            CheckBox auto = Chk(S.L("تشغيل مع ويندوز (في الخلفية)", "Start with Windows (in background)"), st.Autostart);
            auto.CheckedChanged += delegate { st.Autostart = auto.Checked; st.SaveSettings(); SetAutostart(auto.Checked); };
            CheckBox listed = Chk(S.L("إظهاره في قائمة تطبيقات ويندوز (لوحة التحكم)", "Show in Windows Apps list (Control Panel)"), st.Listed);
            listed.CheckedChanged += delegate { st.Listed = listed.Checked; st.SaveSettings(); Uninstaller.SetListed(listed.Checked); };
            Label exH = Lbl(S.L("تطبيقات مستبعدة من الحساب (علامة = مستبعد)", "Excluded apps (checked = not counted)"), Th.FT, Th.Text, 38);
            CheckedListBox ex = new CheckedListBox(); ex.Height = 190; ex.BackColor = Th.Panel; ex.ForeColor = Th.Text; ex.BorderStyle = BorderStyle.None; ex.CheckOnClick = true; ex.Font = Th.F;
            List<string> apps = new List<string>(st.AllApps()); apps.Sort(StringComparer.OrdinalIgnoreCase);
            foreach (string a in apps) ex.Items.Add(new AppItem(a, st.Display(a)), st.Excluded.Contains(a));
            ex.ItemCheck += delegate(object o, ItemCheckEventArgs e)
            {
                string k = ((AppItem)ex.Items[e.Index]).Key;
                if (e.NewValue == CheckState.Checked) st.Excluded.Add(k); else st.Excluded.Remove(k); st.SaveSettings();
            };
            FlowLayoutPanel b1 = new FlowLayoutPanel(); b1.Height = 50; b1.BackColor = Th.Bg; b1.WrapContents = true;
            b1.Controls.Add(Btn(S.L("تصدير CSV", "Export CSV"), delegate { Export(true); }, false));
            b1.Controls.Add(Btn(S.L("تصدير JSON", "Export JSON"), delegate { Export(false); }, false));
            b1.Controls.Add(Btn(S.L("فتح مجلد البيانات", "Open data folder"), delegate { Process.Start("explorer.exe", st.Dir); }, false));
            Button del = Btn(S.L("حذف كل البيانات", "Delete all data"), delegate { DeleteAll(); }, false); del.BackColor = Color.FromArgb(110, 38, 44); b1.Controls.Add(del);
            Button unin = Btn(S.L("إزالة البرنامج", "Uninstall"), delegate { if (Uninstaller.Run(st, this, 0)) Quit(); }, false); unin.BackColor = Color.FromArgb(110, 38, 44); b1.Controls.Add(unin);
            Stack(p, h, priv, Gap(8), Row(S.L("اللغة", "Language"), lang), Row(S.L("اعتبار الخمول بعد", "Idle after"), idle), Row(S.L("الاحتفاظ بالسجل", "Keep history"), keep),
                Row("", nud), Row("", auto), Row("", listed), Gap(8), exH, ex, Gap(14), b1);
            return p;
        }

        class AppItem { public string Key, Name; public AppItem(string k, string n) { Key = k; Name = n == k ? k : n + "  (" + k + ")"; } public override string ToString() { return Name; } }

        static ComboBox Combo(string[] items, int sel)
        {
            ComboBox c = new ComboBox(); c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.Flat; c.BackColor = Th.Card; c.ForeColor = Th.Text;
            c.Items.AddRange(items); c.SelectedIndex = sel; return c;
        }

        static CheckBox Chk(string t, bool on) { CheckBox c = new CheckBox(); c.Text = t; c.Checked = on; c.AutoSize = false; c.ForeColor = Th.Text; return c; }

        static void SetAutostart(bool on)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                { if (on) k.SetValue("YourTimeOnline", "\"" + Application.ExecutablePath + "\" --tray"); else k.DeleteValue("YourTimeOnline", false); }
            }
            catch { }
        }

        void Export(bool csv)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = csv ? "CSV|*.csv" : "JSON|*.json"; d.FileName = "yourtime-" + DateTime.Today.ToString("yyyy-MM-dd") + (csv ? ".csv" : ".json");
                if (d.ShowDialog(this) != DialogResult.OK) return;
                File.WriteAllText(d.FileName, csv ? st.ExportCsv() : st.ExportJson(), new UTF8Encoding(true));
            }
        }

        void DeleteAll()
        {
            if (MessageBox.Show(this, S.L("سيُحذف كل سجل الاستخدام نهائياً ولا يمكن التراجع. متابعة؟", "All usage history will be permanently deleted. Continue?"), "YourTime",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, S.Rtl ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0) != DialogResult.Yes) return;
            st.DeleteAll(); RefreshAll();
        }

        void Onboard()
        {
            st.Onboarded = true; st.SaveSettings();
            MessageBox.Show(this, S.L("أهلاً بك في YourTime Online.\n\n• يسجّل البرنامج اسم التطبيق الذي تستخدمه ومدته فقط، بلا عناوين نوافذ ولا إنترنت.\n• عند الإغلاق يبقى في الخلفية (أيقونة قرب الساعة).\n• أضف جدولاً من صفحة «الجداول» أو اختر قالباً جاهزاً.",
                "Welcome to YourTime Online.\n\n• It records only the app name and duration - no window titles, no internet.\n• Closing the window keeps it running in the tray.\n• Add a schedule from the Schedules page or pick a preset."),
                "YourTime", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, S.Rtl ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0);
        }
    }
}
