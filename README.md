# 😵 LiveSplit.AutoHitCounter

Shows the hits counted by [AutoHitCounter](https://github.com/borgCode/AutoHitCounter) in [LiveSplit](https://livesplit.org/), counted separately for every split. AutoHitCounter counts hits in the FromSoftware games on PC (Dark Souls Remastered, Dark Souls 2 and 3, Sekiro, Elden Ring, Nightreign), so this works with any of them and any splits.

For now it's a Python script, `hits.py`. It is meant to become a LiveSplit component (see [`TODO.md`](TODO.md)).

## 🚀 Usage

`hits.py` sets two LiveSplit custom variables: `Hits` (the current split) and `Total Hits` (the current run). A *Text* component in the layout with *Custom Variable* checked shows each of them. AutoHitCounter has to be running, but its profile doesn't matter. It can be started and closed at any time.

Start LiveSplit through it:

```sh
uv run hits.py --run "path/to/LiveSplit.exe" -s "splits.lss" -l "layout.lsl"
```

Without `--run`, it connects to a LiveSplit that is already open. It stops when LiveSplit closes.

Splits that are undone get their hits back, and a hit removed by hand in AutoHitCounter is taken off the current split.

## ⚙️ How it works

- AutoHitCounter's overlay server (`localhost:16200`) sends its state over a WebSocket; the script keeps the latest `totalHits`.
- LiveSplit's named pipe (`\\.\pipe\LiveSplit`) gives the current split index, and takes the custom variables.
- The pipe stays open for the whole run, because LiveSplit 1.8.37 never frees a closed one and then hangs on exit. Keeping it open makes LiveSplit log a crash on exit, but only after it has saved everything.
