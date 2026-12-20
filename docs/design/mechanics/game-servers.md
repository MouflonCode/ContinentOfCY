# Game Servers

## Rules

- Mu-style servers are Game Servers.
- Login returns the live Game Server list.
- Each Game Server is an independent process with its own world, chat, and players.
- Players on different Game Servers do not see each other.
- Characters persist on the account. A character created for one Game Server can log out and enter another Game Server.
- Closing the client disconnects that Game Server session and despawns the character for nearby players.
- One account has one live session on a Game Server. A new enter replaces the previous live character for that account.
- Each Game Server loads one spawn file that covers every map on that server. Spawn layout and enemy difficulty can differ between Game Servers.
- Each Game Server generates a stable key on first start and keeps it in `GAME_SERVER_KEY_PATH`. Operators do not choose this key.
- A Game Server registers its key, name, advertised host, port, and heartbeat in Postgres.
- Login lists only Game Servers whose heartbeat is newer than 15 seconds. A down world disappears from the list without a Login restart.
- Enter world fails with `Game Server unavailable.` when the chosen key is missing or stale.
- Game Server names are configurable with `GAME_SERVER_NAME`. The default local names are Lorencia-1 and Lorencia-2, and `GAME1_NAME` / `GAME2_NAME` still set those Compose names.
- The advertised `GAME_SERVER_HOST` must be an address the player can reach. Use `127.0.0.1` only when the client runs on that same machine.
- A Game Server on another machine needs its own `GAME_PORT`, `GAME_SERVER_HOST`, network access to the same Postgres through `CY_DB`, and an open game port.

## Slice status

Implemented with Lorencia-1 and Lorencia-2. Each Game Server simulates movement on a 20 Hz tick and sends authoritative positions only to sessions that currently know the mover. The tick writes those packets into each session outbox, then flushes one batched write per session that has pending frames. Optional `TICK_STATS` lines keep the original tick fields and also report AOI sync, move enqueue, and flush milliseconds. Each Game Server loads `SPAWN_CONFIG` or `default.json`. Extra local worlds can start from the existing game image with `start-game-server.bat NAME PORT`. They appear in Login after they register. A 1 GB packed-bot ramp on the Windows published-port path confirmed 247 bots with tick p95 under 31 ms. 248 and 256 failed on join resets, not tick lag. The open diagnosis is in `docs/reports/stress-bot-join-reset.md`. An in-network town ramp that avoided that reset confirmed 502 packed bots with tick p95 42.06 ms. See `docs/reports/packed-crowd-stress-in-network.md`. A matching in-network field ramp around `(50, 50)` confirmed 128 packed bots with tick p95 44.82 ms. See `docs/reports/packed-field-stress-in-network.md`. `run-stress-watch.bat` holds an in-network crowd so a local Unity client can log in and watch. Starting it again stops a leftover hold and keeps that new crowd up. Town stress bots roam with radius 22 inside the placeholder safe zone.
