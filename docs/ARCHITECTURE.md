# Architecture

```
src/Model   no UI dependencies (unit-tested)
  Models.cs   Sess (one usage span) and Schedule
  Text.cs     T (time helpers) and S (language + duration formatting)
  Sched.cs    schedule windows (overnight aware), pieces per day, validation
  Store.cs    plain-text persistence, aggregation, export
  Tracker.cs  1 s sampler: foreground process + idle detection
src/Ui      owner-drawn controls (RTL aware)
src/MainForm*.cs  partial class: shell, dashboard, schedules, history, settings, nudges
tests       dependency-free test runner
```

Design notes
- Spans are cut at local midnight when stored, so every record belongs to exactly one day.
- A schedule window that crosses midnight belongs to the day it starts on.
- Idle: no input for N minutes ends the session at the time of the last input, not at detection time.
- A gap above 15 s between samples (sleep/hibernate) closes the open session at the last sample.
- Built with the C# 5 compiler that ships in `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319`, so no SDK is required.
