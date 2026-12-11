"""Show AutoHitCounter's hits in LiveSplit, counted separately for every split.

Sets two LiveSplit custom variables: "Hits" (the current split) and "Total Hits" (the current run).
Stops when LiveSplit closes. AutoHitCounter can be started and closed at any time.
"""

import base64
import json
import os
import socket
import subprocess
import time
from pathlib import Path

import click

OVERLAY = ("localhost", 16200)  # AutoHitCounter's overlay server
PIPE = r"\\.\pipe\LiveSplit"
INTERVAL = 0.2  # seconds between checks of the current split
RETRY = 3  # seconds between attempts to reach AutoHitCounter
STARTUP = 60  # seconds to wait for LiveSplit to start


class HitCounter:
    """A minimal WebSocket client that keeps the latest total of AutoHitCounter."""

    def __init__(self):
        self.sock, self.buffer, self.total, self.next_try = None, b"", None, 0.0

    def connect(self):
        """Open the connection, or leave it closed when AutoHitCounter is not running."""
        self.next_try = time.monotonic() + RETRY
        try:
            sock = socket.create_connection(OVERLAY, 0.5)
            key = base64.b64encode(os.urandom(16)).decode()
            sock.sendall(
                f"GET / HTTP/1.1\r\nHost: {OVERLAY[0]}:{OVERLAY[1]}\r\nUpgrade: websocket\r\nConnection: Upgrade\r\n"
                f"Sec-WebSocket-Key: {key}\r\nSec-WebSocket-Version: 13\r\n\r\n".encode()
            )
            data = b""
            while b"\r\n\r\n" not in data:
                chunk = sock.recv(4096)
                if not chunk:
                    raise ConnectionError
                data += chunk
        except OSError:
            return
        sock.setblocking(False)
        self.sock, self.buffer = sock, data.split(b"\r\n\r\n", 1)[1]

    def messages(self):
        """Yield every complete text message in the buffer."""
        while len(self.buffer) >= 2:
            size, start = self.buffer[1] & 0x7F, 2
            if size >= 126:
                start = 4 if size == 126 else 10
                if len(self.buffer) < start:
                    return
                size = int.from_bytes(self.buffer[2:start], "big")
            if len(self.buffer) < start + size:
                return
            opcode, payload = self.buffer[0] & 0x0F, self.buffer[start : start + size]
            self.buffer = self.buffer[start + size :]
            if opcode == 1:
                yield json.loads(payload)

    def update(self):
        """Read new messages and return the total, or None before the first one."""
        if self.sock is None and time.monotonic() >= self.next_try:
            self.connect()
        if self.sock is not None:
            try:
                while True:
                    chunk = self.sock.recv(65536)
                    if not chunk:
                        raise ConnectionError
                    self.buffer += chunk
            except BlockingIOError:
                pass
            except OSError:
                self.sock.close()
                self.sock = None
            for message in self.messages():
                if message["type"] == "state":
                    self.total = message["data"]["totalHits"]
        return self.total


class LiveSplit:
    """Commands to LiveSplit over its named pipe.

    One connection stays open the whole time, because LiveSplit 1.8.37 never frees a closed one and then hangs on exit.
    An open one makes it log a crash on exit, but only after it has saved everything.
    """

    def __init__(self):
        deadline = time.monotonic() + STARTUP
        while True:
            try:
                # Held open for as long as the script runs.
                self.pipe = open(PIPE, "r+b", buffering=0)  # ruff: ignore[open-file-without-context-manager, builtin-open]
                return
            except OSError:
                if time.monotonic() > deadline:
                    raise
                time.sleep(0.5)

    def index(self):
        """Return the number of the current split, or -1 when the timer is not running."""
        self.pipe.write(b"getsplitindex\n")
        reply = b""
        while not reply.endswith(b"\n"):
            chunk = self.pipe.read(64)
            if not chunk:
                raise ConnectionError
            reply += chunk
        return int(reply)

    def show(self, variables):
        """Set custom variables."""
        for name, value in variables.items():
            self.pipe.write(f"setcustomvariable {json.dumps([name, str(value)])}\n".encode())


class Splitter:
    """Turns the running total into hits per split."""

    def __init__(self):
        self.index, self.total, self.starts = -1, 0, {}

    def update(self, index, total):
        """Return (hits in the current split, hits in the run)."""
        if total < self.total:  # a hit was removed by hand, or the counter was reset
            self.starts = {i: min(start, total) for i, start in self.starts.items()}
        if index < 0 or self.index < 0:
            self.starts = {max(index, 0): total}
        elif index > self.index:
            for i in range(self.index + 1, index + 1):
                self.starts[i] = total
        self.index, self.total = index, total
        if index < 0:
            return 0, 0
        # After an undo the older start still counts, so the hits of the undone split come back.
        return total - self.starts.get(index, total), total - min(self.starts.values())


@click.command(help=__doc__, context_settings={"ignore_unknown_options": True})
@click.option("--run", is_flag=True, help="First start LiveSplit: COMMAND is LiveSplit.exe and its arguments.")
@click.argument("command", nargs=-1, type=click.UNPROCESSED)
def main(run, command):
    """Copy the hits until LiveSplit closes."""
    if command and not run:
        raise click.UsageError("Give --run before a command to start.")
    if run:
        if not command:
            raise click.UsageError("--run needs the path of LiveSplit.exe.")
        subprocess.Popen(command, cwd=Path(command[0]).parent)
    counter, splitter, shown = HitCounter(), Splitter(), None
    try:
        livesplit = LiveSplit()
        while True:
            total = counter.update()
            index = livesplit.index()
            if total is not None:
                hits = splitter.update(index, total)
                if hits != shown:
                    livesplit.show({"Hits": hits[0], "Total Hits": hits[1]})
                    shown = hits
            time.sleep(INTERVAL)
    except OSError:
        pass  # LiveSplit was closed


if __name__ == "__main__":
    main()
