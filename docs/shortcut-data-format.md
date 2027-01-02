# Shortcut data format (Issue #3)

Status: proposed. Waiting for the Desktop Developer to confirm the integration points and the Research Specialist to confirm the shortcut data matches this format.

Shortcut data is a UTF-8 JSON array. Every field is a required string.

| Field | Meaning | Example |
|---|---|---|
| id | Unique and permanent: app.platform.action | chrome.windows.new-tab |
| application | Full application name | Google Chrome |
| platform | Windows, macOS or Linux | Windows |
| category | Feature area | Tabs |
| combination | Keys joined with " + " | Ctrl + T |
| description | What it does | Open a new tab |

```json
{
  "id": "chrome.windows.new-tab",
  "application": "Google Chrome",
  "platform": "Windows",
  "category": "Tabs",
  "combination": "Ctrl + T",
  "description": "Open a new tab"
}
```

## Rules

- Do not change an id after it is published, even if the description or keys change.
- Favourites are user settings, saved separately by shortcut id. They are not part of this data.

## How Core provides the data

Core loads `src/QuickKeyPress.Core/Data/shortcuts.json`, which is built into the assembly.
The Desktop application calls `GetShortcutsFor(application, platform)` on `ShortcutManager`.
