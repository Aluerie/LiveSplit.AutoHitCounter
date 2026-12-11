# 📝 TODO

## 🧩 LiveSplit component

The component (`src/`) replaces `hits.py`. It was tested in LiveSplit 1.8.37 against a stand-in for AutoHitCounter's server (start, hits, split, undo, skip, a hit removed by hand, reset), and its `Splitter` gives the same counts as the script's on 3000 random runs.

- [ ] Use it in a real run with AutoHitCounter and the game.
- [ ] Then delete `hits.py` and the Python setup (`pyproject.toml`, `uv.lock`), and start LiveSplit directly from the `Sekiro AUB.lnk` shortcut instead of through `hits.py`.
- [x] Settings in the layout editor: which row a component shows (ratio, current split, total) and its name. Checked in a copy of LiveSplit that two components line up with LiveSplit's own rows.
- [ ] Test the settings page in LiveSplit: switching the row, renaming, saving and reopening the layout.
- [ ] A setting for the port, if needed.
- [x] Remember hits between sessions: the hits PB (fewest hits) in the splits' `Hits PB` variable, every attempt in a `.hits.jsonl` file next to the splits, and *PB Total* and *PB Delta* rows. Tested in a copy of LiveSplit against the stand-in: deltas during a run, a reset mid-run, a finished run with more hits (PB kept), and `Hits PB` saved to the `.lss` from LiveSplit's save prompt.
- [ ] Check the history file and the hits PB after a real session.
- [ ] Use the history: e.g. a script or a page with averages and how often each split is hitless.
- [ ] Publish the DLL as a GitHub release, so others can install it without building.

## 📊 Hits column

LiveSplit 1.8.34 added Custom Variable as a column type of the Splits and Subsplits components, storing a value per segment, and 1.8.35 removed it again because of layout regressions. With it, the `Hits` variable would be a column in the splits.

- [ ] Check whether a LiveSplit release after 1.8.37 brings the Custom Variable column back. If it does, document how to add the column, and make sure the component sets the variable per segment the way the column reads it.
