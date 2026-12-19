# Systems

## Implemented in this milestone

- Login and Game Server processes
- Shared binary protocol
- Character create and enter world
- Account-wide character roster usable on every Game Server
- Click-to-move with local prediction and remote interpolation
- Right-click basic attack
- World health bars above enemies and other targets
- Name plates: players and NPCs always, monsters on hover, target, or combat
- Name plate style and size customization, remembered on the client
- Follow camera that always tracks the character. F10 toggles right-drag rotate and wheel zoom
- Local Game Server chat
- Headless stress clients

## File map

- `Shared/ContinentOfCY.Shared`: packets and DTOs
- `Server/ContinentOfCY.Login`: login host
- `Server/ContinentOfCY.Game`: Game Server host
- `Server/ContinentOfCY.Persistence`: EF Core and PostgreSQL
- `Tools/HeadlessClient`: bots
- `Client/Assets/Scripts`: Unity client
- `Client/Assets/Scripts/World/FollowCamera.cs`: orbit follow camera
- `Client/Assets/Scripts/World/EntityMotion.cs`: local prediction and remote movement interpolation
- `Client/Assets/Scripts/World/EntityHealthBar.cs`: billboard health bar above non-local entities
- `Client/Assets/Scripts/World/EntityNamePlate.cs`: billboard name plate above entities
- `Client/Assets/Scripts/World/NamePlateVisual.cs`: modern, minimal, and classic name plate drawing
- `Client/Assets/Scripts/World/NamePlateSettings.cs`: remembered name plate style and size
- `Client/Assets/Scripts/World/NamePlateTracker.cs`: hover, target, and combat name visibility
- `Client/Assets/Resources/PlaceholderLit.mat`: URP Lit material for placeholder ground and characters
- `Client/Assets/Plugins/Shared/ContinentOfCY.Shared.dll`: Unity copy of Shared

## Runtime

- `docker compose up --build` starts Postgres, Login on 7100, Lorencia-1 on 7201, Lorencia-2 on 7202
- Headless bots: set `BOT_COUNT` and `GAME_SERVER_ID`, then run `Tools/HeadlessClient`
