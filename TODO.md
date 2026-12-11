# 📝 TODO

## 🧩 LiveSplit component

Replace `hits.py` with a LiveSplit component: a C# DLL for LiveSplit's `Components` folder, added to the layout, so it needs no Python, no launcher and no named pipe.

- [ ] Project: .NET Framework 4.8 class library referencing `LiveSplit.Core.dll` and `UpdateManager.dll` from a LiveSplit install, with a component factory.
- [ ] Follow the current split from LiveSplit's state events (split, undo, skip, reset) instead of polling the pipe.
- [ ] Port the WebSocket client to `ClientWebSocket`, reconnecting when AutoHitCounter starts or closes.
- [ ] Port `Splitter` (per-split counting, undo, hits removed by hand).
- [ ] Draw `Hits` and `Total Hits` itself, with settings in the layout editor, and keep setting the `Hits` and `Total Hits` custom variables too.
- [ ] Decide whether to remember the PB's hits per split, to show e.g. "2 (PB 0)". LiveSplit doesn't store them, so the component would keep its own file.
- [ ] Delete `hits.py` and the Python setup once the component works in a real run.

## 📊 Hits column

LiveSplit 1.8.34 added Custom Variable as a column type of the Splits and Subsplits components, storing a value per segment, and 1.8.35 removed it again because of layout regressions. With it, the `Hits` variable would be a column in the splits.

- [ ] Check whether a LiveSplit release after 1.8.37 brings the Custom Variable column back. If it does, document how to add the column, and make sure the component sets the variable per segment the way the column reads it.
