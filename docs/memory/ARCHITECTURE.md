# Architecture

## Processes

- **Login Server**: authenticates accounts, returns the live Game Server list from Postgres heartbeats, and issues a short-lived enter token.
- **Game Server**: owns one world instance, player sessions, movement, facing, player and monster pathfinding, combat locks, chase-to-range with line of sight, melee, projectile, and line delivery, attack cooldowns, enemy spawn config, monster roaming, monster aggro and chase, Area of Interest, monster death and respawn, and local chat. One account has one live session. A new enter replaces a leftover session for that account.
- **PostgreSQL**: accounts, account-wide characters, persisted appearance including hair style, persisted position, and live Game Server registration.
- **Unity Client**: player-facing client. World entities spawn as an empty root plus a visual child. The client presents appearance, placeholder gear, and skill animation keys. The Game Server stays authoritative.
- **Headless Client**: console bots that speak the same Shared protocol.

## Networking

- TCP, length-prefixed binary packets.
- Shared opcode and DTO definitions live in `Shared/ContinentOfCY.Shared`.
- Clients send intent. Game Servers simulate and broadcast.

## Scale model

- Login stays thin and owns the account-wide character roster.
- Each Game Server is one process and one world.
- Each Game Server loads one JSON spawn file at startup. The file lists maps and spawn points, including per-enemy aggro radius, leash radius, home radius, and move speed. Live enemies are created only for hosted maps. If `SPAWN_CONFIG` is unset, the Game Server uses `config/spawns/default.json`.
- Each Game Server generates a stable key, registers in Postgres, and heartbeats. Login lists only live registrations.
- More players are handled by starting more Game Server processes, including on other machines. A new world appears after it registers.
- Game Servers use async sockets, a 20 Hz fixed tick, a spatial-hash Area of Interest, nearby-only entity broadcasts, player-driven aggro queries, a busy list for chasing monsters, and batched persistence.
- Each Game Server session owns an outbound buffer. The tick encodes nearby frames into those buffers, then flushes one write per session. Join, chat, and leave use the same outbox so they cannot cut into a mid-frame tick write.
- `run-stress.bat` measures packed-bot capacity on a 1 GB Game Server and records tick time, CPU, and Docker RAM in `docs/reports/packed-crowd-stress.md`. Host bots join through Docker published ports. The open join-reset diagnosis is in `docs/reports/stress-bot-join-reset.md`. An in-network ramp that bypasses that published-port path confirmed 338 packed bots; see `docs/reports/packed-crowd-stress-in-network.md`.
- The live test map spans `-100` to `100`. Players enter view at 40 units and leave at 46 units. Live enemies are capped at 4096.
- Walk-grid pathfinding lives in Shared so the Unity client and Game Server search the same map. Shared obstacle boxes mark blocked cells on that grid. Found paths are string-pulled so open-map travel stays straight. The Unity client predicts hold-to-move along that path, predicts chase-to-range with the same firing-stand search and steering as the Game Server, and interpolates other entities between server snapshots. The Game Server stays authoritative for movement, facing, sight, and hits.
