# Game Servers

## Rules

- Mu-style servers are Game Servers.
- Login returns the Game Server list.
- Each Game Server is an independent process with its own world, chat, and players.
- Players on different Game Servers do not see each other.
- Characters persist on the account. A character created for one Game Server can log out and enter another Game Server.

## Slice status

Implemented with Lorencia-1 and Lorencia-2. Each Game Server simulates movement on a 20 Hz tick and broadcasts authoritative positions.
