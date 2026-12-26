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
        // ---------------------------------------------------------------- schedules
        Panel PageSched()
        {
            Panel p = Page();
            Label h = Lbl(S.L("الجداول", "Schedules"), Th.FH, Th.Text, 44);
            Label d = Lbl(S.L("نشاط: ساعات تسمح فيها بالاستخدام (مع حد اختياري). راحة: ساعات تريد أن تبقى فيها بعيداً عن الحاسوب. التنبيهات لطيفة وتُرسل مرة واحدة يومياً لكل جدول.",
                "Active: hours where use is fine (optional limit). Rest: hours to stay away. Nudges are gentle, once a day per schedule."), Th.FS, Th.Muted, 44);
            d.TextAlign = ContentAlignment.TopLeft;
            FlowLayoutPanel bar = new FlowLayoutPanel(); bar.Height = 48; bar.WrapContents = false; bar.BackColor = Th.Bg;
            bar.Controls.Add(Btn(S.L("إضافة جدول", "Add schedule"), delegate { EditSched(null); }, true));
            bar.Controls.Add(Btn(S.L("تعديل", "Edit"), delegate { if (sList.SelectedId > 0) EditSched(Find(sList.SelectedId)); }, false));
            bar.Controls.Add(Btn(S.L("حذف", "Delete"), delegate { DeleteSched(); }, false));
            bar.Controls.Add(Btn(S.L("قوالب جاهزة", "Presets"), delegate(object o, EventArgs e) { PresetMenu((Control)o); }, false));
            sList = new SchedRows(); sList.Empty = S.L("لا جداول. اضغط «إضافة جدول» أو اختر قالباً جاهزاً.", "No schedules. Press Add or pick a preset.");
            sList.Toggled += delegate(int id) { ToggleSched(id); };
            sList.Opened += delegate(int id) { EditSched(Find(id)); };
            Stack(p, h, d, bar, Gap(8), sList);
            return p;
        }

        Schedule Find(int id) { foreach (Schedule s in st.Schedules) if (s.Id == id) return s; return null; }

        void DeleteSched()
        {
            Schedule s = Find(sList.SelectedId); if (s == null) return;
            if (MessageBox.Show(this, S.L("حذف الجدول «", "Delete schedule \"") + s.Name + S.L("»؟", "\"?"), "YourTime", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, S.Rtl ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0) != DialogResult.Yes) return;
            st.Schedules.Remove(s); st.SaveSchedules(); sList.SelectedId = -1; RefreshAll();
        }

        void PresetMenu(Control anchor)
        {
            ContextMenuStrip m = new ContextMenuStrip(); m.RightToLeft = S.Rtl ? RightToLeft.Yes : RightToLeft.No;
            m.Items.Add(S.L("دوام (سبت–خميس 8:00–16:00)", "Workday (Sat–Thu 8:00–16:00)"), null, delegate { AddPreset(S.L("الدوام", "Workday"), 0, 0x7F & ~(1 << 5), 480, 960, 0); });
            m.Items.Add(S.L("راحة الليل (23:00–07:00 يومياً)", "Night rest (23:00–07:00 daily)"), null, delegate { AddPreset(S.L("راحة الليل", "Night rest"), 1, 0x7F, 1380, 420, 0); });
            m.Items.Add(S.L("العطلة (الجمعة، حد ساعتين)", "Weekend (Fri, 2h limit)"), null, delegate { AddPreset(S.L("العطلة", "Weekend"), 0, 1 << 5, 540, 1320, 120); });
            m.Show(anchor, new Point(0, anchor.Height));
        }

        void AddPreset(string name, int kind, int days, int a, int b, int limit)
        {
            Schedule s = new Schedule(); s.Id = st.NextId(); s.Name = name; s.Kind = kind; s.Days = days; s.Start = a; s.End = b; s.Limit = limit;
            st.Schedules.Add(s); st.SaveSchedules(); RefreshAll();
        }

        void EditSched(Schedule s)
        {
            bool isNew = s == null; Schedule w = new Schedule();
            if (!isNew) { w.Name = s.Name; w.Kind = s.Kind; w.Days = s.Days; w.Start = s.Start; w.End = s.End; w.Limit = s.Limit; w.On = s.On; }
            else { w.Name = ""; w.Days = 0x7F & ~(1 << 5); w.Start = 480; w.End = 960; }
            using (Form f = new Form())
            {
                f.Text = isNew ? S.L("جدول جديد", "New schedule") : S.L("تعديل الجدول", "Edit schedule");
                f.FormBorderStyle = FormBorderStyle.FixedDialog; f.MaximizeBox = false; f.MinimizeBox = false; f.StartPosition = FormStartPosition.CenterParent;
                f.BackColor = Th.Bg; f.ForeColor = Th.Text; f.Font = Th.F; f.ClientSize = new Size(500, 470);
                f.RightToLeft = S.Rtl ? RightToLeft.Yes : RightToLeft.No; f.RightToLeftLayout = S.Rtl;
                TextBox name = new TextBox(); name.Text = w.Name; name.BackColor = Th.Card; name.ForeColor = Th.Text; name.BorderStyle = BorderStyle.FixedSingle; name.MaxLength = 40;
                ComboBox kind = new ComboBox(); kind.DropDownStyle = ComboBoxStyle.DropDownList; kind.FlatStyle = FlatStyle.Flat; kind.BackColor = Th.Card; kind.ForeColor = Th.Text;
                kind.Items.Add(S.L("نشاط (ساعات الاستخدام المقبول)", "Active (use is fine)")); kind.Items.Add(S.L("راحة (ابتعد عن الحاسوب)", "Rest (stay away)")); kind.SelectedIndex = w.Kind;
                DateTimePicker t1 = TimePick(w.Start), t2 = TimePick(w.End);
                NumericUpDown lim = new NumericUpDown(); lim.Minimum = 0; lim.Maximum = 1440; lim.Value = w.Limit; lim.BackColor = Th.Card; lim.ForeColor = Th.Text;
                FlowLayoutPanel days = new FlowLayoutPanel(); days.WrapContents = true; days.BackColor = Th.Bg;
                int[] order = { 6, 0, 1, 2, 3, 4, 5 }; CheckBox[] cb = new CheckBox[7];
                for (int i = 0; i < 7; i++)
                { CheckBox c = new CheckBox(); c.Text = S.Day((DayOfWeek)order[i]); c.Checked = (w.Days & (1 << order[i])) != 0; c.AutoSize = true; c.Tag = order[i]; cb[i] = c; days.Controls.Add(c); }
                Label hint = new Label(); hint.ForeColor = Th.Muted; hint.Font = Th.FS; hint.Height = 40; hint.Text = S.L("الحد بالدقائق (0 = بلا حد) ويخص جداول النشاط. إذا كانت النهاية قبل البداية فالفترة تعبر منتصف الليل.", "Limit in minutes (0 = none), for Active schedules. If end is before start the window crosses midnight.");
                Label err = new Label(); err.ForeColor = Th.Bad; err.Height = 24;
                Button ok = Btn(S.L("حفظ", "Save"), null, true), cancel = Btn(S.L("إلغاء", "Cancel"), null, false);
                ok.DialogResult = DialogResult.None; cancel.DialogResult = DialogResult.Cancel; f.CancelButton = cancel;
                ok.Click += delegate
                {
                    Schedule n = new Schedule(); n.Name = name.Text.Trim(); n.Kind = kind.SelectedIndex; n.Start = t1.Value.Hour * 60 + t1.Value.Minute; n.End = t2.Value.Hour * 60 + t2.Value.Minute;
                    n.Limit = (int)lim.Value; n.Days = 0; foreach (CheckBox c in cb) if (c.Checked) n.Days |= 1 << (int)c.Tag;
                    string v = Sched.Validate(n); if (v != null) { err.Text = v; return; }
                    if (isNew) { n.Id = st.NextId(); n.On = true; st.Schedules.Add(n); }
                    else { s.Name = n.Name; s.Kind = n.Kind; s.Start = n.Start; s.End = n.End; s.Limit = n.Limit; s.Days = n.Days; }
                    st.SaveSchedules(); f.DialogResult = DialogResult.OK;
                };
                FlowLayoutPanel btns = new FlowLayoutPanel(); btns.Height = 48; btns.BackColor = Th.Bg; btns.Controls.Add(ok); btns.Controls.Add(cancel);
                Panel box = new Panel(); box.Dock = DockStyle.Fill; box.Padding = new Padding(22, 16, 22, 10);
                Stack(box, Row(S.L("الاسم", "Name"), name), Row(S.L("النوع", "Type"), kind), Row(S.L("من", "From"), t1), Row(S.L("إلى", "To"), t2), Row(S.L("الحد (دقيقة)", "Limit (min)"), lim),
                    Row(S.L("الأيام", "Days"), days, 72), hint, err, btns);
                f.Controls.Add(box);
                if (f.ShowDialog(this) == DialogResult.OK) RefreshAll();
            }
        }

        static DateTimePicker TimePick(int min)
        {
            DateTimePicker d = new DateTimePicker(); d.Format = DateTimePickerFormat.Custom; d.CustomFormat = "HH:mm"; d.ShowUpDown = true;
            d.Value = DateTime.Today.AddMinutes(min); return d;
        }

        static Control Row(string label, Control c) { return Row(label, c, 44); }
        static Control Row(string label, Control c, int h)
        {
            Panel r = new Panel(); r.Height = h; r.Padding = new Padding(0, 6, 0, 6);
            c.Dock = DockStyle.Fill; r.Controls.Add(c);
            Label l = new Label(); l.Text = label; l.Dock = DockStyle.Left; l.Width = 130; l.TextAlign = ContentAlignment.MiddleLeft; l.ForeColor = Th.Muted; r.Controls.Add(l);
            return r;
        }
    }
}
