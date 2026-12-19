# Architecture

## Processes

- **Login Server**: authenticates accounts, returns the Game Server list, and issues a short-lived enter token.
- **Game Server**: owns one world instance, player sessions, movement, combat, attack cooldowns, monster death and respawn, and local chat.
- **PostgreSQL**: accounts, account-wide characters, and persisted position.
- **Unity Client**: player-facing client.
- **Headless Client**: console bots that speak the same Shared protocol.

## Networking

- TCP, length-prefixed binary packets.
- Shared opcode and DTO definitions live in `Shared/ContinentOfCY.Shared`.
- Clients send intent. Game Servers simulate and broadcast.

## Scale model

- Login stays thin and owns the account-wide character roster.
- Each Game Server is one process and one world.
- More players are handled by starting more Game Server containers.
- Game Servers use async sockets, pooled buffers, a 20 Hz fixed tick, nearby broadcasts, and batched persistence.
- The Unity client predicts the local character after a move click and interpolates other entities between server snapshots. The Game Server stays authoritative.
