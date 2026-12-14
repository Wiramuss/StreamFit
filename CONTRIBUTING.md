# Contributing to StreamFit

Thanks for helping. Bug reports, phone presets, translations and code are all welcome.

By taking part you agree to follow the [Code of Conduct](CODE_OF_CONDUCT.md).

## Reporting bugs and asking for features

Use the [issue templates](https://github.com/Wiramuss/StreamFit/issues/new/choose). For a bug, include your Windows version, GPU, phone, the steps and an excerpt from `%APPDATA%\StreamFit\streamfit.log`. Remove anything private first.

Security problems go through [SECURITY.md](SECURITY.md), not public issues.

## Adding a phone preset

Presets live in `src/StreamFit/Resources/presets.json`:

```json
{ "name": "Samsung Galaxy S25 Ultra", "width": 3120, "height": 1440 }
```

Use the screen resolution in pixels, long side first, from the manufacturer's spec page. Or open a "Phone preset request" issue.

## Development setup

You need Windows and the .NET 10 SDK.

```
git clone https://github.com/Wiramuss/StreamFit.git
cd StreamFit
dotnet build
dotnet test
dotnet run --project src/StreamFit
```

Layout:

- `src/StreamFit/Core`: display switching, log watcher, profiles, localisation (`Strings.cs`)
- `src/StreamFit/UI`: WPF pages, themes, tray
- `tests/StreamFit.Tests`: unit tests for the core logic

## Translations

All UI text is in `src/StreamFit/Core/Strings.cs` (English and Turkish dictionaries). Every key must exist in both. To add a language, add a dictionary and extend `Loc`.

## Screenshots

The images in `docs/screenshots` are generated from sample data, never from a real machine. After a UI change, rebuild and run:

```
StreamFit.exe --screenshots docs/screenshots
```

Check the result before committing. Do not commit screenshots that show your own paths, device names, IP addresses or usernames.

## Pull requests

1. Fork the repository and create a branch from `main`.
2. Keep the change focused; explain why in the description.
3. Make sure `dotnet build` has no errors and `dotnet test` passes. CI runs both.
4. Add or update tests for core logic, and update `CHANGELOG.md` for user-visible changes.
5. Follow the `.editorconfig` settings.

The display must always be restorable: any change that touches `DisplayModeService` or `SessionController` needs extra care and should say how it was tested.
