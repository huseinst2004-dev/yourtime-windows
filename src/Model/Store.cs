using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace YourTime
{
    public class Store
    {
        public string Dir;
        public Dictionary<int, List<Sess>> Days = new Dictionary<int, List<Sess>>();
        public List<Schedule> Schedules = new List<Schedule>();
        public HashSet<string> Excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public int IdleMin = 5, Retention = 90;
        public bool Nudges, Autostart, Onboarded, Listed = true;
        string fSess, fSet, fSched, fNames;
        static readonly string[] DefaultExcluded = { "lockapp", "shellexperiencehost", "searchhost", "startmenuexperiencehost", "explorer", "textinputhost", "yourtime", "searchapp", "taskmgr" };

        public Store(string dir = null)
        {
            Dir = dir ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YourTimeOnline");
            Directory.CreateDirectory(Dir);
            fSess = Path.Combine(Dir, "sessions.csv");
            fSet = Path.Combine(Dir, "settings.txt");
            fSched = Path.Combine(Dir, "schedules.txt");
            fNames = Path.Combine(Dir, "names.txt");
            LoadSettings(); LoadSchedules(); LoadNames(); LoadSessions();
        }

        void LoadSettings()
        {
            if (!File.Exists(fSet))
            {
                foreach (string e in DefaultExcluded) Excluded.Add(e);
                S.Lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "ar";
                SaveSettings(); return;
            }
            foreach (string line in File.ReadAllLines(fSet, Encoding.UTF8))
            {
                int i = line.IndexOf('='); if (i < 0) continue;
                string k = line.Substring(0, i), v = line.Substring(i + 1);
                int n;
                switch (k)
                {
                    case "lang": S.Lang = v == "en" ? "en" : "ar"; break;
                    case "idle": if (int.TryParse(v, out n) && n >= 1 && n <= 60) IdleMin = n; break;
                    case "keep": if (int.TryParse(v, out n) && n >= 7) Retention = n; break;
                    case "nudges": Nudges = v == "1"; break;
                    case "autostart": Autostart = v == "1"; break;
                    case "onboarded": Onboarded = v == "1"; break;
                    case "listed": Listed = v != "0"; break;
                    case "ex": if (v.Length > 0) Excluded.Add(v); break;
                }
            }
        }

        public void SaveSettings()
        {
            StringBuilder b = new StringBuilder();
            b.AppendLine("lang=" + S.Lang); b.AppendLine("idle=" + IdleMin); b.AppendLine("keep=" + Retention);
            b.AppendLine("nudges=" + (Nudges ? 1 : 0)); b.AppendLine("autostart=" + (Autostart ? 1 : 0));
            b.AppendLine("onboarded=" + (Onboarded ? 1 : 0)); b.AppendLine("listed=" + (Listed ? 1 : 0));
            foreach (string e in Excluded) b.AppendLine("ex=" + e);
            File.WriteAllText(fSet, b.ToString(), Encoding.UTF8);
        }

        void LoadSchedules()
        {
            if (!File.Exists(fSched)) return;
            foreach (string line in File.ReadAllLines(fSched, Encoding.UTF8))
            {
                string[] p = line.Split('|'); if (p.Length < 8) continue;
                try
                {
                    Schedule s = new Schedule();
                    s.Id = int.Parse(p[0]); s.Name = p[1]; s.Kind = int.Parse(p[2]); s.Days = int.Parse(p[3]);
                    s.Start = int.Parse(p[4]); s.End = int.Parse(p[5]); s.Limit = int.Parse(p[6]); s.On = p[7] == "1";
                    Schedules.Add(s);
                }
                catch { }
            }
        }

        public void SaveSchedules()
        {
            StringBuilder b = new StringBuilder();
            foreach (Schedule s in Schedules)
                b.AppendLine(string.Join("|", new string[] { s.Id.ToString(), s.Name.Replace("|", " "), s.Kind.ToString(), s.Days.ToString(), s.Start.ToString(), s.End.ToString(), s.Limit.ToString(), s.On ? "1" : "0" }));
            File.WriteAllText(fSched, b.ToString(), Encoding.UTF8);
        }

        public int NextId() { int m = 0; foreach (Schedule s in Schedules) if (s.Id > m) m = s.Id; return m + 1; }

        void LoadNames()
        {
            if (!File.Exists(fNames)) return;
            foreach (string line in File.ReadAllLines(fNames, Encoding.UTF8))
            { int i = line.IndexOf('='); if (i > 0) Names[line.Substring(0, i)] = line.Substring(i + 1); }
        }

        public void SetName(string app, string desc)
        {
            Names[app] = desc;
            File.AppendAllText(fNames, app + "=" + desc.Replace("\r", " ").Replace("\n", " ") + Environment.NewLine, Encoding.UTF8);
        }

        public string Display(string app)
        {
            string d; if (Names.TryGetValue(app, out d) && d.Trim().Length > 0) return d; return app;
        }

        void LoadSessions()
        {
            if (!File.Exists(fSess)) return;
            long cutoff = T.MsOfLocal(DateTime.Today.AddDays(-Retention));
            bool dropped = false;
            foreach (string line in File.ReadAllLines(fSess, Encoding.UTF8))
            {
                string[] p = line.Split(','); if (p.Length < 3) continue;
                long s, e; if (!long.TryParse(p[0], out s) || !long.TryParse(p[1], out e) || e <= s) continue;
                if (e < cutoff) { dropped = true; continue; }
                Put(p[2], s, e);
            }
            if (dropped) RewriteSessions();
        }

        void Put(string app, long s, long e)
        {
            int k = T.DayKey(T.Local(s));
            List<Sess> l; if (!Days.TryGetValue(k, out l)) { l = new List<Sess>(); Days[k] = l; }
            Sess x = new Sess(); x.S = s; x.E = e; x.App = app; l.Add(x);
        }

        void RewriteSessions()
        {
            StringBuilder b = new StringBuilder();
            foreach (List<Sess> l in Days.Values) foreach (Sess x in l) b.AppendLine(x.S + "," + x.E + "," + x.App);
            File.WriteAllText(fSess, b.ToString(), Encoding.UTF8);
        }

        /// <summary>Adds a span, cut at local midnights so every record belongs to one day.</summary>
        public void AddSpan(string app, long s, long e)
        {
            app = app.Replace(",", "_");
            long cur = s;
            StringBuilder b = new StringBuilder();
            int guard = 0;
            while (cur < e && guard++ < 400)
            {
                DateTime ld = T.Local(cur);
                long nm = T.MsOfLocal(ld.Date.AddDays(1));
                long end = (nm <= cur) ? e : Math.Min(e, nm);
                Put(app, cur, end);
                b.AppendLine(cur + "," + end + "," + app);
                cur = end;
            }
            File.AppendAllText(fSess, b.ToString(), Encoding.UTF8);
        }

        public void DeleteAll()
        {
            Days.Clear();
            try { if (File.Exists(fSess)) File.Delete(fSess); } catch { }
        }

        public List<Sess> Day(DateTime d)
        {
            List<Sess> l; return Days.TryGetValue(T.DayKey(d), out l) ? l : new List<Sess>();
        }

        public double[] Hourly(DateTime d, string app)
        {
            double[] h = new double[24];
            foreach (Sess s in Day(d))
            {
                if (app != null && !string.Equals(s.App, app, StringComparison.OrdinalIgnoreCase)) continue;
                double a = (T.Local(s.S) - d.Date).TotalSeconds, b = (T.Local(s.E) - d.Date).TotalSeconds;
                if (a < 0) a = 0; if (b > 86400) b = 86400;
                for (int i = 0; i < 24; i++)
                {
                    double lo = Math.Max(a, i * 3600.0), hi = Math.Min(b, (i + 1) * 3600.0);
                    if (hi > lo) h[i] += hi - lo;
                }
            }
            return h;
        }

        public double DayTotal(DateTime d, string app)
        {
            double t = 0;
            foreach (Sess s in Day(d))
                if (app == null || string.Equals(s.App, app, StringComparison.OrdinalIgnoreCase)) t += (s.E - s.S) / 1000.0;
            return t;
        }

        public double[] DailyTotals(DateTime from, int n, string app)
        {
            double[] r = new double[n];
            for (int i = 0; i < n; i++) r[i] = DayTotal(from.AddDays(i), app);
            return r;
        }

        public List<KeyValuePair<string, double>> Apps(DateTime from, int n)
        {
            Dictionary<string, double> m = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < n; i++)
                foreach (Sess s in Day(from.AddDays(i)))
                { double v; m.TryGetValue(s.App, out v); m[s.App] = v + (s.E - s.S) / 1000.0; }
            List<KeyValuePair<string, double>> l = new List<KeyValuePair<string, double>>(m);
            l.Sort(delegate(KeyValuePair<string, double> a, KeyValuePair<string, double> b) { return b.Value.CompareTo(a.Value); });
            return l;
        }

        public HashSet<string> AllApps()
        {
            HashSet<string> r = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (List<Sess> l in Days.Values) foreach (Sess s in l) r.Add(s.App);
            foreach (string e in Excluded) r.Add(e);
            return r;
        }

        /// <summary>Seconds of use overlapping [st, en).</summary>
        public double Overlap(DateTime st, DateTime en)
        {
            long a = T.MsOfLocal(st), b = T.MsOfLocal(en); double t = 0;
            for (DateTime d = st.Date; d <= en.Date; d = d.AddDays(1))
                foreach (Sess s in Day(d))
                {
                    long lo = Math.Max(a, s.S), hi = Math.Min(b, s.E);
                    if (hi > lo) t += (hi - lo) / 1000.0;
                }
            return t;
        }

        public string ExportCsv()
        {
            StringBuilder b = new StringBuilder("date,start,end,app,seconds\r\n");
            foreach (Sess s in AllSorted())
                b.Append(T.Local(s.S).ToString("yyyy-MM-dd") + "," + T.Local(s.S).ToString("HH:mm:ss") + "," + T.Local(s.E).ToString("HH:mm:ss") + "," + s.App + "," + ((s.E - s.S) / 1000) + "\r\n");
            return b.ToString();
        }

        public string ExportJson()
        {
            StringBuilder b = new StringBuilder("[\r\n"); bool first = true;
            foreach (Sess s in AllSorted())
            {
                if (!first) b.Append(",\r\n"); first = false;
                b.Append("  {\"start\":\"" + T.Local(s.S).ToString("yyyy-MM-ddTHH:mm:ss") + "\",\"end\":\"" + T.Local(s.E).ToString("yyyy-MM-ddTHH:mm:ss") +
                    "\",\"app\":\"" + s.App.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\",\"seconds\":" + ((s.E - s.S) / 1000) + "}");
            }
            return b.Append("\r\n]").ToString();
        }

        List<Sess> AllSorted()
        {
            List<Sess> l = new List<Sess>();
            foreach (List<Sess> x in Days.Values) l.AddRange(x);
            l.Sort(delegate(Sess a, Sess b) { return a.S.CompareTo(b.S); });
            return l;
        }
    }
}
