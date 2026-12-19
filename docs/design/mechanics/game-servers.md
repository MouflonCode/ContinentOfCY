# Game Servers

## Rules

- Mu-style servers are Game Servers.
- Login returns the Game Server list.
- Each Game Server is an independent process with its own world, chat, and players.
- Players on different Game Servers do not see each other.
- Characters persist on the account. A character created for one Game Server can log out and enter another Game Server.
- Each Game Server loads one spawn file that covers every map on that server. Spawn layout and enemy difficulty can differ between Game Servers.
- Login reads the world list from `GAME_SERVER_CATALOG`, defaulting to `config/game-servers.json`. Each entry has `id`, `name`, `host`, and `port`.
- `GAME{id}_NAME` overrides the catalog name. Each Game Server still reads `GAME_SERVER_NAME`.
- Adding a world means starting another Game Server process, adding its catalog entry, and restarting Login. Code does not need to be rebuilt.
- The catalog `host` must be an address the player can reach. Use `127.0.0.1` only when the client runs on that same machine.
- A Game Server on another machine needs a unique `GAME_SERVER_ID`, its own `GAME_PORT`, network access to the same Postgres through `CY_DB`, and an open game port.
- Auto-register and heartbeats are a later follow-up. Until then Login lists the catalog loaded at startup.

## Slice status

Implemented with Lorencia-1 and Lorencia-2 from `Server/config/game-servers.json`. Each Game Server simulates movement on a 20 Hz tick and broadcasts authoritative positions. Each Game Server loads its own spawn file at startup, or `default.json` when no per-id file exists. Names default to Lorencia-1 and Lorencia-2 and can be changed with `GAME1_NAME` and `GAME2_NAME`. Extra local worlds can start from the existing game image with `start-game-server.bat`.
