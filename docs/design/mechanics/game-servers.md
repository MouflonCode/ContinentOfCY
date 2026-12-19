# Game Servers

## Rules

- Mu-style servers are Game Servers.
- Login returns the Game Server list.
- Each Game Server is an independent process with its own world, chat, and players.
- Players on different Game Servers do not see each other.
- Characters persist on the account. A character created for one Game Server can log out and enter another Game Server.
- Each Game Server loads one spawn file that covers every map on that server. Spawn layout and enemy difficulty can differ between Game Servers.
- Game Server names are configurable. Login reads `GAME1_NAME` and `GAME2_NAME`. Each Game Server reads `GAME_SERVER_NAME`.

## Slice status

Implemented with Lorencia-1 and Lorencia-2. Each Game Server simulates movement on a 20 Hz tick and broadcasts authoritative positions. Each Game Server loads its own spawn file at startup. Names default to Lorencia-1 and Lorencia-2 and can be changed with `GAME1_NAME` and `GAME2_NAME`.
