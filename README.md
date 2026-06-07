# Modern Minesweeper

A native Windows desktop Minesweeper built with **C# + WinUI 3 (Windows App SDK)**
on **.NET 10**, styled to match the Windows 11 / Fluent design language — Mica
backdrop, rounded flat tiles, accent-aware theming, and smooth reveal / flag
animations.

![Beginner board](docs/screenshot.png)

## Features

### Modern look
- **Mica backdrop**, extended title bar, and rounded corners throughout.
- **Theme-aware** light / dark support with a one-tap toggle; uses the Windows
  system accent color for buttons and highlights.
- Cells are **flat Fluent tiles** (no classic 3D bevel) with:
  - a smooth **scale hover** animation,
  - a **fade reveal** as the cover tile dissolves,
  - a **fade flag** transition,
  - an **exploded-mine** highlight on loss.
- Numbers **1–8** use a clean, legible, high-contrast color palette.
- A reset **emoji face** (🙂 / 😎 / 😵) plus a polished win / loss overlay card.

### Gameplay
- **Left-click reveals**, **right-click flags / unflags**.
- Empty (zero-adjacent) cells **flood-fill** their neighbours; numbered cells
  show the adjacent mine count.
- **First click is always safe** — mines are placed *after* the first click and
  the clicked cell (and, where there's room, its neighbours) is guaranteed clear.
- Hitting a mine ends the game; revealing every non-mine cell wins.
- Difficulties: **Beginner** (9×9, 10), **Intermediate** (16×16, 40),
  **Expert** (16×30, 99), and a validated **Custom** dialog.
- Header bar with a **mine counter**, **reset** button, and an **elapsed timer**
  that starts on the first click.

### Stats (persisted to disk)
- Saved as JSON via `System.Text.Json` to
  `%LocalAppData%\ModernMinesweeper\stats.json`, loaded on startup and written
  on each game end.
- **Per difficulty:** games played, games won, win rate, best (fastest) time,
  and average win time.
- **Per game record:** result, total time taken, and number of cells revealed
  (moves) before the game ended.
- A **recent-games history log** and a **Stats dialog** showing all of the
  above, with a confirm-guarded **Reset Stats** button.

## Project layout

```
ModernMinesweeper.sln
├── ModernMinesweeper.Core/        # Pure game logic — net10.0, no UI deps
│   ├── Models/                    # Cell, GameDifficulty, GameResult, Statistics
│   └── Services/                  # GameEngine (rules), StatsService (persistence)
├── ModernMinesweeper/             # WinUI 3 app — net10.0-windows
│   ├── App.xaml(.cs)              # Application entry, loads stats
│   ├── MainWindow.xaml(.cs)       # Thin host: Mica backdrop + title bar
│   ├── GameView.xaml(.cs)         # Game UI: command bar, header, board, overlay
│   ├── app.manifest               # Per-monitor DPI awareness
│   ├── ViewModels/                # GameViewModel, CellViewModel, StatsViewModel
│   ├── Views/                     # StatsDialog, CustomDifficultyDialog
│   ├── Helpers/                   # CellPalette, value converters
│   └── Styles/                    # Theme brushes + flat cell-tile style
└── ModernMinesweeper.Tests/       # xUnit tests for the Core library
```

The code follows **MVVM**, with the pure rules and persistence deliberately
split into a cross-platform **`ModernMinesweeper.Core`** library: `GameEngine`
holds the UI-independent rules and `StatsService` the JSON persistence, so both
can be unit-tested on any runner. The WinUI app layers presentation on top —
`GameViewModel` orchestrates a session (board, timer, win/loss) and each tile
binds to a `CellViewModel`.

## Tests & CI

The logic is covered by an xUnit suite (`ModernMinesweeper.Tests`):

```bash
dotnet test ModernMinesweeper.Tests/ModernMinesweeper.Tests.csproj
```

GitHub Actions (`.github/workflows/build.yml`) runs two jobs on every push / PR:

- **Logic tests · Linux** — restores and runs the full test suite (rules engine
  + persistence) on `ubuntu-latest`.
- **Build app · Windows** — compiles the WinUI 3 app for x64 on `windows-latest`
  (a WinUI 3 / `net10.0-windows` target can only be built on Windows).

## Requirements

- Windows 10 1809 (build 17763) or later — Windows 11 recommended for Mica.
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022 17.14+ (or Visual Studio 2026) with the **Windows App SDK /
  WinUI** workload, or JetBrains Rider, or the command line.

## Build & run

### Visual Studio / Rider
Open `ModernMinesweeper.sln`, pick a platform (x64 or ARM64), and press **F5**.

### Command line
```powershell
dotnet build ModernMinesweeper.sln -c Debug

# Run (a runtime identifier is required for an unpackaged WinUI app):
dotnet run --project ModernMinesweeper -r win-x64
```

> This is configured as an **unpackaged** app (`WindowsPackageType=None`) so it
> runs straight from `dotnet run` / F5. If your machine doesn't already have the
> Windows App Runtime, install it from
> <https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads>, or add
> `-p:WindowsAppSDKSelfContained=true` to the build to bundle it.

## Controls

| Action            | Input                          |
| ----------------- | ------------------------------ |
| Reveal a cell     | Left-click                     |
| Flag / unflag     | Right-click                    |
| New game / reset  | The emoji face button          |
| Change difficulty | The **Difficulty** dropdown    |
| View statistics   | The **Stats** button           |
| Light / dark      | The theme toggle button        |

## Notes

- The app targets **.NET 10** and the **Windows App SDK 1.8** servicing line
  (`Microsoft.WindowsAppSDK` in `ModernMinesweeper.csproj`). `Microsoft.Windows.SDK.BuildTools`
  flows in transitively, so it isn't pinned. Bump `Microsoft.WindowsAppSDK` to the
  latest stable on NuGet if you prefer.
- The SDK is pinned to the .NET 10 feature band via `global.json`, so the build
  is deterministic across machines and CI even when newer SDKs are installed.
