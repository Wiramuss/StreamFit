<p align="center">
  <img src="docs/icon.png" width="96" alt="StreamFit icon">
</p>

<h1 align="center">StreamFit</h1>

<p align="center">
  <b>Make Steam Link fill your phone's screen.</b><br>
  StreamFit matches your PC display to your phone's aspect ratio while you stream with Steam Remote Play, then puts everything back when you stop.
</p>

<p align="center">
  <a href="https://github.com/Wiramuss/StreamFit/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/Wiramuss/StreamFit?sort=semver"></a>
  <a href="https://github.com/Wiramuss/StreamFit/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/Wiramuss/StreamFit/total"></a>
  <a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/github/license/Wiramuss/StreamFit"></a>
  <a href="https://github.com/Wiramuss/StreamFit/actions/workflows/ci.yml"><img alt="Build status" src="https://github.com/Wiramuss/StreamFit/actions/workflows/ci.yml/badge.svg"></a>
  <a href="#security--virus-scan"><img alt="Scanned on VirusTotal" src="https://img.shields.io/badge/VirusTotal-scanned%20every%20release-394EFF?logo=virustotal&logoColor=white"></a>
</p>

<p align="center">
  English | <a href="README.tr.md">Türkçe</a>
</p>

<p align="center">
  <img src="docs/screenshots/devices-dark-en.png" width="860" alt="StreamFit Devices page with a Samsung Galaxy S25 Ultra profile and suggested stream resolutions">
</p>

## Screenshots

<table>
  <tr>
    <td><img src="docs/screenshots/status-light-en.png" alt="Status page showing an active stream"></td>
    <td><img src="docs/screenshots/gpu-guide-light-en.png" alt="Step-by-step GPU guide for adding a custom resolution"></td>
  </tr>
  <tr>
    <td align="center"><sub>Status: live session, current and native mode</sub></td>
    <td align="center"><sub>GPU guide: add the resolution in a few steps</sub></td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/guide-light-en.png" alt="Setup guide with Steam and Steam Link settings"></td>
    <td><img src="docs/screenshots/settings-light-en.png" alt="Settings page"></td>
  </tr>
  <tr>
    <td align="center"><sub>Setup guide: Steam, Steam Link and phone settings</sub></td>
    <td align="center"><sub>Settings: language, tray, autostart</sub></td>
  </tr>
</table>

Every screenshot comes in dark and light themes and in English and Turkish: see [`docs/screenshots`](docs/screenshots). They are generated from sample data with `StreamFit.exe --screenshots <folder>`.

## What it does

Your desktop is 16:9. Most phones are taller, around 19.5:9, so Steam Link shows black bars on the sides.

```
Before                         After (with StreamFit)
+--------------------------+   +--------------------------+
|##|                    |##|   |                          |
|##|   16:9 picture     |##|   |   19.5:9 picture fills   |
|##|                    |##|   |   the whole phone screen |
+--------------------------+   +--------------------------+
 black bars on the sides        no bars
```

StreamFit watches Steam's streaming log. When a session starts, it changes the primary display to a resolution that matches your phone (for example 1920x888). When the session ends, it restores your normal resolution. It uses the standard Windows display API, so it works with any GPU.

## Features

- Detects Steam Remote Play and Steam Link sessions automatically.
- Switches the display when the stream starts and restores it when it ends, on exit, and on the next launch after a crash.
- One profile per phone or tablet, matched by the Steam client name; built-in presets that you can extend with a JSON file.
- Resolution suggestions that match the phone's aspect ratio and fit your monitor.
- Tells you whether the resolution exists on your display and shows vendor-specific steps (NVIDIA, AMD, Intel) to add it.
- Safe 10-second test that reverts on its own.
- Setup guide for Steam, Steam Link, Samsung and network settings.
- Tray icon with pause, "Restore resolution now" and exit; optional start with Windows.
- Dark and light theme, English and Turkish.
- No network access, no telemetry, MIT licensed.

## Requirements

- Windows 10 or 11 (64-bit)
- Steam with Remote Play on the PC, and the Steam Link app on the phone
- A custom resolution added once in your GPU control panel (StreamFit detects whether it exists and shows you how)

## Download

Get `StreamFit.exe` from the [Releases page](https://github.com/Wiramuss/StreamFit/releases/latest). It is a single self-contained file, so no installation or .NET runtime is needed. Verify it first if you like: see [Security & virus scan](#security--virus-scan).

## Quick start

1. Run `StreamFit.exe`.
2. Open **Devices**, pick your phone from the presets (or type its screen size) and choose one of the suggested stream resolutions.
3. If the badge says **Not added yet**, press **How to add it** and follow the steps for your GPU. Then press **Re-check**. Use **Test now (10 s)** to try it safely.
4. Open **Setup guide** and apply the Steam and Steam Link settings once.
5. Start a stream from Steam Link. StreamFit does the rest and stays in the tray.

Tip: press **Detect last connected device** after your first stream so the profile only applies to that phone.

## Add the custom resolution to your GPU

Use the exact numbers shown in StreamFit (for example 1920 x 888, 60 Hz or your display's refresh rate).

### NVIDIA
1. Open NVIDIA Control Panel (right-click the desktop). If it is missing, install it from the Microsoft Store.
2. Display, Change resolution, **Customize...**
3. Tick **Enable resolutions not exposed by the display**, then **Create Custom Resolution...**
4. Enter the horizontal pixels, vertical lines and refresh rate. Leave timing on Automatic.
5. Click **Test**, then **Yes**, then **OK**.
6. Display, **Adjust desktop size and position**: Scaling mode **Aspect ratio**, Perform scaling on **GPU**. Apply.

### AMD
1. Open AMD Software: Adrenalin Edition.
2. Settings (gear icon), **Display**.
3. Next to **Custom Resolutions** click **Create New** and accept the warning.
4. Enter the horizontal and vertical resolution and refresh rate, then **Save**.
5. Set **Scaling Mode** to **Preserve aspect ratio**.

### Intel
1. Open Intel Graphics Command Center (Microsoft Store).
2. **Display**, **Custom resolution**.
3. Enter width, height and refresh rate, click **Add** and accept the warning.
4. Set scaling to **Maintain aspect ratio**.

## Steam host settings (on the PC)

Steam, Settings, Remote Play, **Advanced Host Options**:

- **Streaming display resolution**: **Match host**. StreamFit changes the host resolution itself, and Steam's own custom option does not restore it afterwards.
- Refresh rate: **Match host**.
- Enable hardware encoding.
- Enable **Prioritize network traffic**.

## Steam Link client settings (on the phone)

Steam Link, Settings, Streaming, **Advanced**:

- Framerate limit: 120 if your phone supports it, otherwise 60.
- Bandwidth limit: 50 to 100 Mbps on Wi-Fi 6 or 5 GHz.
- Quality: Beautiful or Balanced.

For the best result, connect the PC with Ethernet and the phone to 5 GHz Wi-Fi.

## Phone-specific tips

- **Samsung**: Settings, Display, **Full screen apps** (older versions: **Camera cutout**), set Steam Link to full screen. Under **Motion smoothness** choose Adaptive or High (120 Hz).
- **iPhone**: nothing to set. Steam Link fills the screen.

## Troubleshooting

**Black bars are still there.**
Check that the badge on the Devices page says "Available on this display", that Steam's streaming display resolution is **Match host**, and that the phone's full screen setting is on. Look at the Status page: it shows whether a session was detected and which profile was used.

**My PC screen looks stretched or odd during the stream.**
This is expected. The stream shows the same display your monitor shows, so while you stream the monitor runs at the phone's aspect ratio. It returns to normal when the stream ends.

**I am stuck on the wrong resolution.**
Right-click the tray icon and choose **Restore resolution now**, or press the same button on the Status page. StreamFit also restores the saved resolution when it exits and the next time it starts, even after a crash or restart. As a last resort, set the resolution in Windows Settings, System, Display.

**Nothing happens when I start a stream.**
Make sure watching is on (Status page) and that "Steam streaming log found" is green. The log is `streaming_log.txt` in Steam's `logs` folder.

**Where are the logs?**
`%APPDATA%\StreamFit\streamfit.log` (open it from Settings, Open data folder). Settings are in `settings.json` in the same folder.

**Windows SmartScreen warns about the file.**
See [Security & virus scan](#security--virus-scan).

## FAQ

**Does it work with Moonlight / Sunshine?**
Not yet. StreamFit currently supports Steam Remote Play and Steam Link only.

**Does it change my game settings?**
No. It only changes the primary display mode during a stream and restores it afterwards. Games that read the desktop resolution will see the streaming resolution while you play.

**Which GPUs are supported?**
Any. It uses the Windows `ChangeDisplaySettingsEx` API. The custom resolution itself is added in your GPU's control panel.

**Can I add more phone presets?**
Yes. Create `%APPDATA%\StreamFit\presets.json` with entries like `{ "name": "My phone", "width": 2400, "height": 1080 }` in a JSON array, or [open a phone preset request](https://github.com/Wiramuss/StreamFit/issues/new?template=phone_preset.yml).

**Does it connect to the internet?**
No. See [SECURITY.md](SECURITY.md) for exactly what the app does and does not do.

## Security & virus scan

StreamFit is open source and the executable is built from this repository.

- **Automatic VirusTotal scan.** Every release `StreamFit.exe` is built and uploaded by GitHub Actions ([`release.yml`](.github/workflows/release.yml)) and then scanned on [VirusTotal](https://www.virustotal.com/). The scan link is added to that release's notes.
- **Checksums.** Each release also contains `SHA256SUMS.txt`.
- **Verify your download.** In PowerShell, from the folder with the file:

  ```powershell
  Get-FileHash .\StreamFit.exe -Algorithm SHA256
  ```

  The hash must match the line for `StreamFit.exe` in `SHA256SUMS.txt`.
- **SmartScreen.** The executable is not code-signed, so Windows SmartScreen may show "Windows protected your PC" for a new or rarely downloaded file. Choose **More info**, then **Run anyway** if the checksum matches.
- **Rare false positives.** Single-file .NET apps that change display settings can occasionally be flagged by one or two heuristic engines. If that happens, compare the result with the VirusTotal report linked in the release notes, or build the app yourself (below).
- **The code is open.** Read it, audit it, or build it: see [Build from source](#build-from-source). To report a vulnerability, see [SECURITY.md](SECURITY.md).

## Build from source

Requires the .NET 10 SDK on Windows.

```
dotnet build
dotnet test
dotnet publish src/StreamFit -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true -o dist
```

The executable is written to `dist/StreamFit.exe`. UI text lives in `src/StreamFit/Core/Strings.cs` (English and Turkish).

To regenerate the screenshots from a build: `StreamFit.exe --screenshots docs/screenshots`.

## Contributing

Bug reports, phone presets, translations and pull requests are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md) first.

## License

MIT, see [LICENSE](LICENSE). Copyright 2026 Wiramus.
