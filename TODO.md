# 📝 TODO

## 🧩 LiveSplit component

The component (`src/`) replaces `hits.py`. It was tested in LiveSplit 1.8.37 against a stand-in for AutoHitCounter's server (start, hits, split, undo, skip, a hit removed by hand, reset), and its `Splitter` gives the same counts as the script's on 3000 random runs.

- [ ] Use it in a real run with AutoHitCounter and the game.
- [ ] Then delete `hits.py` and the Python setup (`pyproject.toml`, `uv.lock`), and start LiveSplit directly from the `Sekiro AUB.lnk` shortcut instead of through `hits.py`.
- [x] Settings in the layout editor: which row a component shows (ratio, current split, total) and its name. Checked in a copy of LiveSplit that two components line up with LiveSplit's own rows.
- [ ] Test the settings page in LiveSplit: switching the row, renaming, saving and reopening the layout.
- [ ] A setting for the port, if needed.
- [ ] Decide whether to remember the PB's hits per split, to show e.g. "2 (PB 0)". LiveSplit doesn't store them, so the component would keep its own file.
- [ ] Publish the DLL as a GitHub release, so others can install it without building.

## 📊 Hits column

LiveSplit 1.8.34 added Custom Variable as a column type of the Splits and Subsplits components, storing a value per segment, and 1.8.35 removed it again because of layout regressions. With it, the `Hits` variable would be a column in the splits.

- [ ] Check whether a LiveSplit release after 1.8.37 brings the Custom Variable column back. If it does, document how to add the column, and make sure the component sets the variable per segment the way the column reads it.
