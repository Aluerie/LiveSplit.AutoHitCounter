# 😵 LiveSplit.AutoHitCounter

A [LiveSplit](https://livesplit.org/) component that shows the hits counted by [AutoHitCounter](https://github.com/borgCode/AutoHitCounter), separately for every split. AutoHitCounter counts hits in the FromSoftware games on PC (Dark Souls Remastered, Dark Souls 2 and 3, Sekiro, Elden Ring, Nightreign), so this works with any of them and any splits.

It adds a row to the layout. Add the component once for every row you want, and pick what each one shows in its settings (double-click it in the layout editor), where you can also rename it:

| Row | Default name | Shows |
| --- | --- | --- |
| Hits (Ratio) | `Hits` | `2 / 5`: hits in the current split / hits in the run |
| Hits (Current Split) | `Split Hits` | `2`: hits in the current split |
| Hits (Total) | `Total Hits` | `5`: hits in the run |

All of them share one connection to AutoHitCounter and one count. It also sets the custom variables `Hits` and `Total Hits`, which a *Text* component with *Custom Variable* checked can show instead.

## 📦 Install

1. Close LiveSplit.
2. Copy `LiveSplit.AutoHitCounter.dll` into LiveSplit's `Components` folder.
3. Start LiveSplit: *Edit Layout* → ➕ → *Information* → *AutoHitCounter Hits*, once per row.

AutoHitCounter has to be running while you play, but its profile doesn't matter, and either program can be started or closed at any time. Until AutoHitCounter is found, the rows say `no AutoHitCounter`.

Undone splits get their hits back, skipped splits count none, and a hit removed by hand in AutoHitCounter is taken off the current split. Nothing is saved: the counts start over with every run.

## 🔨 Build

Needs the .NET SDK (8 or later) on Windows. LiveSplit 1.8.37 is built for .NET Framework 4.8.1, and the component builds against the `LiveSplit.Core.dll` of an installed LiveSplit:

```sh
dotnet build src -c Release
```

The DLL lands in `src/bin/Release/`. The default LiveSplit folder is the WinGet one; give another with `-p:LiveSplitDir="C:\path\to\LiveSplit"`. Add `-p:Install=true` to copy the DLL into that LiveSplit's `Components` folder (close LiveSplit first).

## ⚙️ How it works

- AutoHitCounter's overlay server (`ws://localhost:16200`) sends its state over a WebSocket; the component keeps the latest `totalHits`, and reconnects every 3 seconds while AutoHitCounter is closed.
- On every LiveSplit frame it compares that total and LiveSplit's current split with what it saw before (`src/Splitter.cs`).

## 🐍 The old script

`hits.py` is the Python script this component replaces: it starts LiveSplit, polls its named pipe and sets the same two custom variables. It stays until the component has been through a real run (see [`TODO.md`](TODO.md)). Don't use both at once, as they would both set the variables.
