# Security policy

## Supported versions

Only the latest release receives security fixes.

## Reporting a vulnerability

Please do not open a public issue for security problems. Report them privately through GitHub:
[Report a vulnerability](https://github.com/Wiramuss/StreamFit/security/advisories/new).

Include what you found, how to reproduce it and the StreamFit version. You will get a first reply within a few days. Once a fix is released, the advisory is published and you are credited if you wish.

## What StreamFit does

- Reads Steam's `streaming_log.txt` (in Steam's `logs` folder) to notice when a Remote Play session starts and ends. It only reads the file.
- Changes the primary display's resolution and refresh rate through the standard Windows display API (`ChangeDisplaySettingsEx`), and restores it afterwards.
- Stores its settings, a small state file (used to restore the display after a crash) and a log in `%APPDATA%\StreamFit`.
- Writes a value under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` **only if you turn on "Start with Windows"**, and removes it when you turn it off.
- Reads the graphics adapter name (WMI `Win32_VideoController`) to pick the matching GPU guide.
- Opens the Microsoft Store or Windows Explorer only when you click the matching button.

## What StreamFit does not do

- No network access: it makes no HTTP requests and has no update checker or telemetry.
- It does not read or send your Steam credentials, game data, files or screen contents.
- It does not require administrator rights and does not install services or drivers.
- It does not modify Steam or any game.

## Verifying a download

Every release is built by GitHub Actions from this repository, scanned on VirusTotal (link in the release notes) and published with `SHA256SUMS.txt`:

```powershell
Get-FileHash .\StreamFit.exe -Algorithm SHA256
```

The executable is not code-signed, so Windows SmartScreen may warn about it, and single-file .NET apps can occasionally trigger a heuristic false positive. The source is open; you can build it yourself (see the README).
