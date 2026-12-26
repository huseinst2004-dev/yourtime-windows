# YourTime Online for Windows

[![CI](https://github.com/huseinst2004-dev/yourtime-windows/actions/workflows/ci.yml/badge.svg)](https://github.com/huseinst2004-dev/yourtime-windows/actions/workflows/ci.yml)

Screen time and active/rest schedules for your PC. Local only, no account, no internet.
Windows twin of the Android app [yourtime-online](https://github.com/huseinst2004-dev/yourtime-online).

## Features
- Tracks which program you use and for how long (process name only), pauses when you are idle.
- Dashboard: today vs yesterday, peak hour, 24-hour line, most used apps.
- Schedules: *Active* hours (optional daily limit) and *Rest* hours, overnight windows, presets.
- History: day (hourly), week, month; click a bar to open the day, click an app to filter.
- Gentle nudges (off by default), app exclusions, CSV/JSON export, delete-all.
- Tray icon, Arabic / English with RTL layout.

## Run
Download `YourTime.exe` from the latest CI run, or build it yourself (below). Closing the window keeps it in the tray.

## Build and test
No SDK needed, only Windows 10/11:
```powershell
powershell -ExecutionPolicy Bypass -File tests/run.ps1
powershell -ExecutionPolicy Bypass -File build.ps1   # -> dist\YourTime.exe
```

More: [Privacy](docs/PRIVACY.md) · [Architecture](docs/ARCHITECTURE.md) · [Changelog](CHANGELOG.md) · [MIT](LICENSE)
