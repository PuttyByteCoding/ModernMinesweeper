# Modern Minesweeper

Modern Minesweeper on **.NET 10**, shipped as **two front ends that share one
engine**:

- a **native Windows desktop app** in **C# + WinUI 3 (Windows App SDK)** — Mica
  backdrop, rounded flat tiles, accent-aware theming, smooth reveal/flag
  animations;
- a **Blazor WebAssembly web app** that runs in the browser with a matching
  Fluent-inspired look and `localStorage`-backed stats.

Both reuse the same UI-independent game rules (`Core`) and the same
UI-neutral view models (`Presentation`), so gameplay, difficulty, stats, and
win/loss logic are identical and tested once.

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

## Architecture

Four layers, sharing downward — the two UIs are thin and contain almost no game
logic:

```
ModernMinesweeper.Core          (net10.0)   Pure rules + persistence, no UI deps
        ▲
ModernMinesweeper.Presentation  (net10.0)   UI-neutral view models (MVVM)
        ▲                       ▲
ModernMinesweeper (WinUI 3)     ModernMinesweeper.Web (Blazor WASM)
   net10.0-windows                 net10.0 → browser
```

- **`Core`** — `GameEngine` (rules, flood-fill, first-click safety),
  `GameDifficulty`, the stats model, and persistence: `StatsService` plus a
  pluggable `IStatsStore` (`FileStatsStore`, `LocalStorageStatsStore` in the web
  app, `InMemoryStatsStore` for tests).
- **`Presentation`** — `GameViewModel` / `CellViewModel` / `StatsViewModel`
  (CommunityToolkit.Mvvm), with the periodic timer abstracted behind
  `IGameTimer` and colors exposed as hex strings so any UI can consume them. No
  WinUI or web dependencies.
- **`ModernMinesweeper`** (WinUI 3) — XAML views + the platform adapters
  (`DispatcherGameTimer`, `FileStatsStore`, a hex→`Brush` converter).
- **`ModernMinesweeper.Web`** (Blazor WASM) — Razor components + the web
  adapters (`BlazorGameTimer`, `LocalStorageStatsStore`).

```
ModernMinesweeper.sln
├── ModernMinesweeper.Core/         # Models/ + Services/ (engine, stats, stores)
├── ModernMinesweeper.Presentation/ # IGameTimer, Theme/CellColors, ViewModels/
├── ModernMinesweeper/              # WinUI 3 desktop app (net10.0-windows)
│   ├── App / MainWindow / GameView (.xaml/.cs), app.manifest
│   ├── DispatcherGameTimer.cs, Helpers/Converters.cs, Styles/
│   └── Views/                      # StatsDialog, CustomDifficultyDialog
├── ModernMinesweeper.Web/          # Blazor WebAssembly app
│   ├── Program.cs, App.razor, Pages/Home.razor, Layout/, wwwroot/
│   └── Services/                   # BlazorGameTimer, LocalStorageStatsStore
└── ModernMinesweeper.Tests/        # xUnit: engine, persistence, view models
```

## Tests & CI

The logic is covered by an xUnit suite (`ModernMinesweeper.Tests`):

```bash
dotnet test ModernMinesweeper.Tests/ModernMinesweeper.Tests.csproj
```

GitHub Actions (`.github/workflows/build.yml`) runs three jobs on every push / PR:

- **Logic tests · Linux** — runs the full xUnit suite (engine, persistence, and
  the shared view models) on `ubuntu-latest`.
- **Build app · Windows** — compiles the WinUI 3 app for x64 on `windows-latest`
  (a WinUI 3 / `net10.0-windows` target can only be built on Windows).
- **Build web · Linux** — publishes the Blazor WebAssembly static site and
  uploads it as the `web-dist` artifact.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) — enough to
  build the **web app** and run the tests on any OS (Windows / macOS / Linux).
- For the **desktop app**: Windows 10 1809 (build 17763) or later (Windows 11
  recommended for Mica), and Visual Studio 2022 17.14+ / Visual Studio 2026 with
  the **Windows App SDK / WinUI** workload, JetBrains Rider, or the command line.

## Build & run

### Desktop app (WinUI 3 — Windows only)

In Visual Studio / Rider: open `ModernMinesweeper.sln`, pick a platform (x64 or
ARM64), and press **F5**. From the command line:

```powershell
# A runtime identifier is required for an unpackaged WinUI app:
dotnet run --project ModernMinesweeper -r win-x64
```

> Configured as an **unpackaged** app (`WindowsPackageType=None`) so it runs
> straight from `dotnet run` / F5. If you don't already have the Windows App
> Runtime, install it from
> <https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads>, or add
> `-p:WindowsAppSDKSelfContained=true` to bundle it.

### Web app (Blazor WebAssembly — any OS)

```bash
# Live dev server with hot reload:
dotnet run --project ModernMinesweeper.Web

# Or build a static site to deploy to any static host (GitHub Pages, etc.):
dotnet publish ModernMinesweeper.Web -c Release -o ./publish
#   → ./publish/wwwroot
```

Stats are saved in the browser's `localStorage`. (For smaller payloads, install
the optional `wasm-tools` workload: `dotnet workload install wasm-tools`.)

## Distribution (hand the desktop app to someone)

WinUI 3 doesn't support a single self-contained `.exe`, so there are two
ready-to-share formats, both produced by CI and attached to a GitHub Release
when you push a `v*` tag (e.g. `git tag v1.0.0 && git push --tags`):

- **`ModernMinesweeper-win-x64.zip`** — a **self-contained** build (bundles the
  .NET runtime *and* the Windows App SDK). The recipient unzips and runs
  `ModernMinesweeper.exe` with **nothing pre-installed**. Build it locally with:

  ```powershell
  dotnet publish ModernMinesweeper/ModernMinesweeper.csproj `
    -c Release -r win-x64 --self-contained -p:WindowsAppSDKSelfContained=true -o out
  ```

- **`ModernMinesweeper.msix`** — a single signed installer package. CI signs it
  with a **self-signed** certificate, so before installing, the recipient must
  trust it once: right-click the `.msix` → **Properties → Digital Signatures**,
  or import the signing cert into **Local Machine → Trusted People**. (For
  friction-free installs you'd sign with a real code-signing certificate.)

> Unsigned/self-signed builds trigger a **SmartScreen** "unknown publisher"
> prompt — *More info → Run anyway*. Both formats are also available as workflow
> **artifacts** on every CI run, even without a tag.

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
