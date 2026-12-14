# Changelog

All notable changes to StreamFit are documented here.

## [1.0.0] - 2026-12-15

First release.

- Watches Steam's `streaming_log.txt` and detects Remote Play / Steam Link sessions.
- Switches the primary display to a resolution that matches the phone's aspect ratio when a stream starts, and restores the previous mode when it ends.
- Device profiles with an optional client-name match, built-in phone and tablet presets (extendable with a JSON file), and a target resolution calculator.
- Detects whether the resolution exists on the display and shows vendor-specific steps (NVIDIA, AMD, Intel) to add it.
- Safe 10-second test with automatic revert.
- Setup guide for Steam, Steam Link, Samsung and network settings.
- Tray icon with pause, "Restore resolution now" and exit; restores on exit and on the next launch after a crash.
- Start with Windows, single instance, English and Turkish UI, light and dark theme.
