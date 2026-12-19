# Systems

## Implemented in this milestone

- Login and Game Server processes
- Shared binary protocol
- Character create and enter world
- Click-to-move
- Right-click basic attack
- Local Game Server chat
- Headless stress clients

## File map

- `Shared/ContinentOfCY.Shared`: packets and DTOs
- `Server/ContinentOfCY.Login`: login host
- `Server/ContinentOfCY.Game`: Game Server host
- `Server/ContinentOfCY.Persistence`: EF Core and PostgreSQL
- `Tools/HeadlessClient`: bots
- `Client/Assets/Scripts`: Unity client
- `Client/Assets/Plugins/Shared/ContinentOfCY.Shared.dll`: Unity copy of Shared

## Runtime

- `docker compose up --build` starts Postgres, Login on 7100, Lorencia-1 on 7201, Lorencia-2 on 7202
- Headless bots: set `BOT_COUNT` and `GAME_SERVER_ID`, then run `Tools/HeadlessClient`
