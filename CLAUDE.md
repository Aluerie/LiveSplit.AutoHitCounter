# 😵 LiveSplit.AutoHitCounter

Shows AutoHitCounter's hits in LiveSplit, per split. Today it's the Python script `hits.py`; `TODO.md` has the plan to replace it with a C# LiveSplit component. It isn't tied to one game: keep it free of Sekiro-specific code.

## 🔧 Checking changes

- Python: `uv run ruff check`, `uv run ruff format --check` and `uv run ty check` must pass. Dependencies live in `pyproject.toml`, locked in `uv.lock`.
- Test against a real LiveSplit (1.8.37) and AutoHitCounter: the pipe and the overlay server have quirks that only show there (see "How it works" in `README.md`).
