# Privacy

- The app has **no network code**. It never connects to the internet.
- It records only: the process name of the foreground program (for example `chrome`), and start/end times.
- It does **not** read window titles, URLs, file names, keystrokes or screenshots.
- Data lives in `%APPDATA%\YourTimeOnline` as plain text. Settings has "Delete all data" and CSV/JSON export.
- History older than the retention setting (30 / 90 / 365 days) is purged on start.
- Start-with-Windows is off by default; enabling it writes one value under `HKCU\...\Run`.
