# 😵 LiveSplit.AutoHitCounter

A LiveSplit component (C#, `src/`) that shows AutoHitCounter's hits per split. `hits.py` is the Python script it replaces, kept until the component has been through a real run (`TODO.md`). It isn't tied to one game: keep it free of Sekiro-specific code.

## 🔧 Checking changes

- C#: `dotnet build src -c Release` must finish with no warnings. It builds against the WinGet LiveSplit install (`LiveSplitDir` in the csproj); LiveSplit 1.8.37 targets .NET Framework 4.8.1, so the component does too.
- `-p:Install=true` copies the DLL into LiveSplit's `Components` folder. Check that LiveSplit is closed first (`tasklist`), as a running LiveSplit locks the DLL.
- `src/Splitter.cs` must count exactly like `Splitter` in `hits.py`. Compare them on random runs after changing either.
- Test inside LiveSplit without the game: a stand-in WebSocket server on port 16200 (if the user's AutoHitCounter is running, it already holds 16200 and LiveSplit connects to it, not to the stand-in: leave it alone, and test a copy of the DLL built with another port) that sends `{"type": "state", "data": {"totalHits": N}}`, LiveSplit started on copies of a splits and layout file with the component added, and LiveSplit's pipe (`\\.\pipe\LiveSplit`: `starttimer`, `split`, `unsplit`, `skipsplit`, `reset`, `getcustomvariablevalue Hits`) to drive it and read the result. Never test on the user's own splits files.
- Python: `uv run ruff check`, `uv run ruff format --check` and `uv run ty check` must pass while `hits.py` exists.
