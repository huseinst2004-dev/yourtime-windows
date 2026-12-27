# YourTime Online for Windows

[![CI](https://github.com/huseinst2004-dev/yourtime-windows/actions/workflows/ci.yml/badge.svg)](https://github.com/huseinst2004-dev/yourtime-windows/actions/workflows/ci.yml)

Screen time and active/rest schedules for your PC. Local only, no account, no internet.
Windows twin of the Android app [yourtime-online](https://github.com/huseinst2004-dev/yourtime-online).

## Screenshots
Made from generated demo data, not real usage (`tools/make-demo-data.ps1`).

![Today](docs/screenshots/dashboard.png)
![Schedules](docs/screenshots/schedules.png)
![History](docs/screenshots/history.png)
![Settings](docs/screenshots/settings.png)

## Features
- Tracks which program you use and for how long (process name only), pauses when you are idle.
- Dashboard: today vs yesterday, peak hour, 24-hour line, most used apps.
- Schedules: *Active* hours (optional daily limit) and *Rest* hours, overnight windows, presets.
- History: day (hourly), week, month; click a bar to open the day, click an app to filter.
- Gentle nudges (off by default), app exclusions, CSV/JSON export, delete-all.
- Tray icon, Arabic / English with RTL layout.

## Run
Download `YourTime.exe` from the latest CI run, or build it yourself (below). Closing the window keeps it in the tray.

## Remove it
It is a single portable file, and it removes itself:
- **Settings > Uninstall** (or **Settings > Apps** in Windows, where it is listed by default). You choose whether your usage data goes too.
- It deletes the start-with-Windows entry, its line in Apps & features, and the `.exe`. Files you exported are never touched.
- By hand: `YourTime.exe --uninstall` asks the question; add `--silent` to keep your data or `--silent --wipe` to delete it too.
- Untick *Show in Windows Apps list* if you do not want the entry.

## Build and test
No SDK needed, only Windows 10/11:
```powershell
powershell -ExecutionPolicy Bypass -File tests/run.ps1
powershell -ExecutionPolicy Bypass -File build.ps1   # -> dist\YourTime.exe
```

More: [Privacy](docs/PRIVACY.md) · [Architecture](docs/ARCHITECTURE.md) · [Changelog](CHANGELOG.md) · [MIT](LICENSE)

## Options
- `--data=<folder>` keeps all data in another folder, with its own single-instance lock. Handy for demos and testing.
- `--uninstall [--silent [--wipe]]` removes the program (see above).
- `--tray` starts hidden in the tray, `--page=0..3` opens a page, `--shot=file.png` saves a picture of it and exits.
- `powershell -File tools/make-demo-data.ps1 -Dir <folder>` fills a folder with made-up data to try the app with.
