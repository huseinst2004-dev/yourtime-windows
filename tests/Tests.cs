using System;
using System.Collections.Generic;
using System.IO;
using YourTime;

/// <summary>Dependency-free test runner (no SDK needed). Exit code = number of failures.</summary>
static class Tests
{
    static int fails, total;
    static void Eq(object want, object got, string name)
    {
        total++;
        if (!Equals(want, got)) { fails++; Console.WriteLine("FAIL " + name + ": want <" + want + "> got <" + got + ">"); }
    }
    static void True(bool v, string name) { Eq(true, v, name); }

    static Schedule Sc(int start, int end, int days) { Schedule s = new Schedule(); s.Start = start; s.End = end; s.Days = days; s.Name = "x"; return s; }

    static string Tmp() { string d = Path.Combine(Path.GetTempPath(), "yt-test-" + Guid.NewGuid().ToString("N")); return d; }

    static int Main()
    {
        S.Lang = "en";
        // --- durations
        Eq("0 m", S.Dur(0), "dur zero");
        Eq("<1 m", S.Dur(30), "dur under a minute");
        Eq("5 m", S.Dur(300), "dur minutes");
        Eq("2 h", S.Dur(7200), "dur hours");
        Eq("1 h 30 m", S.Dur(5400), "dur hours+min");
        Eq("07:05", S.Hm(425), "hm");

        // --- schedule windows
        DateTime mon = new DateTime(2026, 12, 21, 10, 0, 0); // a Monday
        DateTime a, b;
        Schedule day = Sc(480, 960, 0x7F);
        True(Sched.Instance(day, mon, out a, out b), "inside day window");
        Eq(new DateTime(2026, 12, 21, 8, 0, 0), a, "window start");
        True(!Sched.Instance(day, mon.AddHours(7), out a, out b), "after window");
        Schedule night = Sc(1380, 420, 0x7F);
        True(Sched.Instance(night, new DateTime(2026, 12, 22, 2, 0, 0), out a, out b), "overnight window after midnight");
        Eq(new DateTime(2026, 12, 21, 23, 0, 0), a, "overnight starts previous day");
        Schedule monOnly = Sc(1380, 420, 1 << (int)DayOfWeek.Monday);
        True(Sched.Instance(monOnly, new DateTime(2026, 12, 22, 2, 0, 0), out a, out b), "Mon-only night covers Tue 02:00");
        True(!Sched.Instance(monOnly, new DateTime(2026, 12, 23, 2, 0, 0), out a, out b), "Mon-only night skips Wed 02:00");
        List<int[]> pc = Sched.Pieces(night, new DateTime(2026, 12, 22));
        Eq(2, pc.Count, "overnight gives two pieces on one day (tail + head)");

        // --- validation
        Eq(null, Sched.Validate(day), "valid schedule");
        Schedule bad = Sc(100, 100, 0x7F); Eq("Start and end are the same", Sched.Validate(bad), "same start/end");
        Schedule nodays = Sc(100, 200, 0); Eq("Pick at least one day", Sched.Validate(nodays), "no days");

        // --- store: midnight split, totals, hourly, persistence
        string dir = Tmp();
        Store st = new Store(dir);
        DateTime d0 = new DateTime(2026, 12, 20, 23, 30, 0);
        st.AddSpan("chrome", T.MsOfLocal(d0), T.MsOfLocal(d0.AddMinutes(60)));
        Eq(1800.0, st.DayTotal(new DateTime(2026, 12, 20), null), "day1 gets 30 min");
        Eq(1800.0, st.DayTotal(new DateTime(2026, 12, 21), null), "day2 gets 30 min");
        double[] h = st.Hourly(new DateTime(2026, 12, 20), null);
        Eq(1800.0, h[23], "hour 23 bucket");
        Eq(0.0, h[22], "hour 22 empty");
        st.AddSpan("code", T.MsOfLocal(d0.AddHours(-11)), T.MsOfLocal(d0.AddHours(-9)));
        Eq(7200.0, st.DayTotal(new DateTime(2026, 12, 20), "code"), "per-app total");
        List<KeyValuePair<string, double>> apps = st.Apps(new DateTime(2026, 12, 20), 2);
        Eq("code", apps[0].Key, "apps sorted by time, code first");
        Eq(2, apps.Count, "two apps");
        Eq(1800.0, st.Overlap(new DateTime(2026, 12, 20, 23, 45, 0), new DateTime(2026, 12, 21, 0, 15, 0)), "overlap exact 30 min");
        Store again = new Store(dir);
        Eq(1800.0, again.DayTotal(new DateTime(2026, 12, 20), "chrome"), "reload keeps data");
        True(again.ExportCsv().StartsWith("date,start,end,app,seconds"), "csv header");
        True(again.ExportJson().StartsWith("["), "json array");
        again.DeleteAll();
        Eq(0.0, again.DayTotal(new DateTime(2026, 12, 20), null), "delete all");

        // --- schedule persistence
        Schedule s1 = new Schedule(); s1.Id = st.NextId(); s1.Name = "A|B"; s1.Kind = 1; s1.Days = 5; s1.Start = 10; s1.End = 20; s1.Limit = 7;
        st.Schedules.Add(s1); st.SaveSchedules();
        Store reload = new Store(dir);
        Eq(1, reload.Schedules.Count, "schedule reloaded");
        Eq("A B", reload.Schedules[0].Name, "pipe sanitized");
        Eq(7, reload.Schedules[0].Limit, "limit kept");

        try { Directory.Delete(dir, true); } catch { }
        Console.WriteLine(total + " checks, " + fails + " failed");
        return fails;
    }
}
