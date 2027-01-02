# QuickKeyPress

QuickKeyPress shows the keyboard shortcuts of the application you are currently using in a small
floating panel that stays on top of other windows, so you do not have to leave what you are doing to
look a shortcut up.

> **Status: early prototype.** This repository contains the Avalonia desktop application and its
> floating shortcut panel. The shortcut data source (`QuickKeyPress.Core`) is not in this repository
> yet, so the application runs on temporary sample data.

## Features

### Implemented in this repository

- **Desktop application** (C# / Avalonia) with a main window.
- **Floating shortcut panel**: borderless, always on top, opened from the main window.
- **Sample shortcuts** in the panel: `Ctrl + C` Copy, `Ctrl + V` Paste, `Ctrl + Z` Undo,
  `Ctrl + S` Save.
- **Moving the panel** by dragging its header.
- **Adjusting the panel's transparency** with the opacity slider (40%-100%).
- **Pin the panel where you want it**: the position is remembered per screen and restored at launch,
  and it is always kept inside the visible work area, so a monitor that is no longer attached cannot
  leave the panel off-screen.
- **Hold Ctrl to show the panel** at its pinned spot, without taking focus from the application you
  are in; releasing Ctrl hides it. Windows uses a low-level keyboard hook, Linux/X11 reads the
  keyboard state from the X server. A settings checkbox turns it off.
- **Favourites**: star a shortcut and it is listed first, ahead of the other shortcuts.
- **Text-field context**: while a text field has focus the panel shows the text-editing shortcuts
  (cut, copy, paste, undo, select all, delete) instead of the general list.
- **Shortcut data separated from the UI** behind `IShortcutProvider`, with
  `SampleShortcutProvider` as the temporary implementation.
- **Automated tests** (55): placement clamping, settings round-trip, favourites ordering and
  persistence, context switching, the Ctrl hold state machine, the shortcut provider, view models,
  the drag controller, and headless UI tests that render the real windows with Skia and check the
  rendered pixels.

### Planned, not implemented yet

Nothing in this list works today; it is tracked in the issues.

- Real shortcut data and per-application lookup from `QuickKeyPress.Core` (issue #2) and the shared
  shortcut data model (issue #3).
- **Per-application shortcut sets for the Google apps (Gmail, Docs, Sheets) and for VS Code.**
  Today the panel shows one general set plus the text-editing set, all from sample data.
- Real per-application context detection. Today the context is detected inside the application
  itself, not in the application you are using.
- The Ctrl watch on macOS; it is implemented for Windows and X11 only.
- The final visual design from the Figma work (issues #7 and #8), including the light theme.
- Windows packaging and an installer, searching inside the panel, and a settings window.

## Technologies

| Area | Used |
| --- | --- |
| Language and runtime | C# and .NET 10 |
| UI framework | Avalonia UI 12.2.2 (Fluent theme, bundled Inter font) |
| Tests | xUnit v3 with Avalonia.Headless and Skia rendering |

## Running the application

### Windows

1. Install the .NET 10 SDK: <https://dotnet.microsoft.com/download/dotnet/10.0>
2. Clone the repository and go to its folder:

   ```powershell
   git clone https://github.com/IGIFI-IT/QuickKeyPress.git
   cd QuickKeyPress
   ```

3. Run the application:

   ```powershell
   dotnet run --project src/QuickKeyPress.App
   ```

4. In the main window, press **Open panel** to show the floating panel.

In Visual Studio 2026, open `QuickKeyPress.slnx`, set `QuickKeyPress.App` as the startup project and
press F5.

### Linux and macOS

The same commands work, because Avalonia is cross-platform:

```bash
dotnet run --project src/QuickKeyPress.App
```

On Linux the desktop needs a window compositor for the panel's transparency to show what is behind
the panel.

### Build and tests

```bash
dotnet build
dotnet test
```

`dotnet test` also writes screenshots of the real windows to `artifacts/screenshots/`.

## Installing it without the .NET SDK

**Planned, not shipped yet.** There is no release to download today: the only way to run the
application right now is from source with the .NET 10 SDK, as described above.

Once the test suite is green, a separate self-contained build is produced for each platform. The .NET
runtime is bundled inside it, so nothing has to be installed first, and Windows is the first target.
The `Packaged builds` workflow (`.github/workflows/packaged-builds.yml`) runs the tests, then
publishes one single-file build per platform and uploads it as an artifact of that run, downloadable
from the Actions tab:

| Artifact | File in the artifact | Runs on |
| --- | --- | --- |
| `QuickKeyPress-win-x64` | `QuickKeyPress-win-x64.zip`, about 47 MB | Windows 10/11 x64, no SDK needed |
| `QuickKeyPress-linux-x64` | `QuickKeyPress-linux-x64.tar.gz`, about 47 MB | Linux x64, no SDK needed |
| `QuickKeyPress-osx-x64` | `QuickKeyPress-osx-x64.tar.gz`, about 49 MB | macOS x64, no SDK needed |

To run it on Windows without the SDK: download and unzip `QuickKeyPress-win-x64.zip`, then start
`QuickKeyPress.App.exe`. Nothing else needs installing.

## Project structure

```
QuickKeyPress.slnx                     solution
global.json                            pins the .NET SDK
src/QuickKeyPress.App/                 desktop application (Avalonia)
  Program.cs                           entry point
  App.axaml, App.axaml.cs              application, theme and startup
  Models/Shortcut.cs                   one shortcut entry
  Services/IShortcutProvider.cs        how the UI gets shortcuts (Core plugs in here)
  Services/SampleShortcutProvider.cs   temporary sample data
  ViewModels/                          main window and panel view models
  Views/MainWindow.axaml               main window
  Views/FloatingPanelWindow.axaml      floating panel
  Controls/PanelDragController.cs      drag-to-move logic
tests/QuickKeyPress.App.Tests/         unit and headless UI tests
docs/screenshots/                      screenshots used in the issues and pull requests
```

The agreed layout is `src/QuickKeyPress.App/` for the desktop application and `src/QuickKeyPress.Core/`
for the Core library. The Core project is tracked in issue #2 and is not in this repository yet.

## Screenshots

![Main window](docs/screenshots/main-window.png)

![Floating panel at 100% opacity](docs/screenshots/panel-100.png)

![Floating panel at 55% opacity](docs/screenshots/panel-55.png)

## Roadmap

1. Initial Avalonia application with a main window (#4).
2. Floating shortcut panel prototype (#5).
3. Core project: shortcut data model and API (#2, #3), then a Core-backed `IShortcutProvider`.
4. Per-application shortcut sets for the Google apps (Gmail, Docs, Sheets) and VS Code, and real
   per-application context detection, once Core provides the data (#2, #3).
5. Visual design from Figma (#7, #8), including the light theme.
6. The Ctrl watch on macOS, search inside the panel, a settings window.
7. QA pass on a Windows build (#9, #10) and packaging.

## Contributing

- Work on a branch per issue (`feature/<topic>` or `docs/<topic>`) and open a pull request that links
  the issue with `Closes #<number>`.
- Keep `dotnet build` and `dotnet test` green before pushing.
- Keep shortcut data out of the views: read it through `IShortcutProvider` so the Core project can
  provide it.
- Agree data model changes with the Core Developer and the Research Specialist first (issue #3).
- Do not describe planned features as working, in the README or in a pull request.
