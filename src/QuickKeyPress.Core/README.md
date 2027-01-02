# QuickKeyPress.Core

Shortcut model and sample data (Google Chrome and Visual Studio Code, Windows only).

## Usage

```csharp
using QuickKeyPress.Core;

var shortcutManager = new ShortcutManager();

var shortcuts = shortcutManager.GetShortcutsFor("Google Chrome", "Windows");
// or, for the system the app is running on:
var current = shortcutManager.GetShortcutsFor("Visual Studio Code");

foreach (var s in shortcuts)
    Console.WriteLine($"{s.Combination}: {s.Description}");
```

An unknown application or platform returns an empty list.

## Build

```
dotnet build src/QuickKeyPress.Core
```
