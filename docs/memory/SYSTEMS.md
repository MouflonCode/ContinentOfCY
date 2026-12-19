# Systems

## Implemented in this milestone

- Login and Game Server processes
- Shared binary protocol
- Character create and enter world, with catalog swatches and a live 3D appearance preview
- Client disconnect on close, and one live account session per Game Server
- Player appearance from Gender, Skin, EyeColor, and HairColor on spawn, rendered on a character visual child
- Placeholder equipment loadout and sockets for Head, Armor, Gloves, Boots, MainHand, and OffHand. The stance toggle writes MainHand visual ids. Helmet HideHair hides placeholder hair
- Skill animation keys play on the character visual through a placeholder pulse player
- Account-wide character roster usable on every Game Server
- Hold-to-move with shared walk-grid pathfinding, string-pulled waypoints, local prediction, and remote interpolation. Release stops the walk. Mobile uses an on-screen Move stick. Chase-to-range uses the same AttackStand firing point on the client and Game Server. Open ground keeps direct steering.
- Left-click standard attack and right-click selected skill, with click-to-lock, chase-to-range, line of sight, melee hits, delayed projectile damage, and line-skill path hits. Targeting covers the body, health bar, and name plate. Targeted melee, ranged attacks, and spells turn the caster toward the target and wait until facing before they fire.
- Skill bar with Dummy Slash, Dummy Shot, Dummy Bolt, and Dummy Beam, plus a temporary Unarmed / Melee / Bow stance toggle.
- Placeholder combat presentation: animation pulse on the character visual, melee flash, arrow, magic bolt, and line beam.
- Shared obstacle boxes on the walk grid, placeholder wall cubes, click-on-wall walk to the nearest open cell, and blocked-shot chase to a firing stand.
- Visible dummy death, unspawn, and respawn on a reusable monster lifecycle
- Per-Game Server enemy spawn files for maps, coordinates, counts, roam radius, aggro radius, leash radius, home radius, move speed, and enemy attributes
- Idle enemy roaming with staggered thinks and budgeted grid pathfinding
- Monster aggro, chase, melee swings, leash, and return to spawn. Chase and return steer directly while the straight line is walkable, otherwise they pathfind around walls.
- Spatial-hash Area of Interest with enter and leave spawn/despawn
- Generated Game Server keys, Postgres registration, and heartbeats so Login lists only live worlds
- World health bars above enemies, other players, and the local character
- Floating damage numbers above the target when the local player deals or takes a hit
- Name plates: players and NPCs always, monsters on hover, target, or combat
- Name plates default to a smaller Mu-like cyan name on a translucent dark plate; style and size are remembered on the client
- Follow camera that always tracks the character. Camera rotate and zoom start off each session. F10 toggles middle-drag rotate and wheel zoom
- Local Game Server chat
- Headless stress clients

## File map

- `Shared/ContinentOfCY.Shared`: packets and DTOs
- `Server/ContinentOfCY.Login`: login host
- `Server/ContinentOfCY.Game`: Game Server host
- `Server/ContinentOfCY.Persistence`: EF Core and PostgreSQL
- `Tools/HeadlessClient`: bots
- `Client/Assets/Scripts`: Unity client
- `Client/Assets/Scripts/World/FollowCamera.cs`: orbit follow camera. F10 enables middle-drag rotate and wheel zoom
- `Client/Assets/Scripts/World/ClickInput.cs`: left-click standard attack, right-click selected skill, and local chase prediction
- `Client/Assets/Scripts/Ui/SkillBarView.cs`: skill bar and stance toggle
- `Client/Assets/Scripts/Combat/CombatPresenter.cs`: animation and VFX hooks keyed by skill
- `Client/Assets/Scripts/World/WorldEntityFactory.cs`: empty entity root plus character or monster visual child
- `Client/Assets/Scripts/World/PlaceholderAppearanceRenderer.cs`, `AppearanceCatalogSO.cs`, and `CharacterAppearanceMapper.cs`: appearance bytes to placeholder body, eyes, and hair
- `Client/Assets/Scripts/App/CharacterCreatePreview.cs` and `CharacterCreateForm.cs`: live create preview and catalog swatches
- `Client/Assets/Scripts/World/EquipmentLoadout.cs`, `CharacterSocketRig.cs`, and `ItemVisualCatalogSO.cs`: presentation loadout and slot sockets
- `Client/Assets/Scripts/World/PlaceholderCharacterAnimPlayer.cs` and `CharacterAnimCatalogSO.cs`: skill AnimationKey playback seam
- `Client/Assets/Scripts/App/PresentationTester.cs`: Play Mode appearance, loadout, stance, and animation-key checks
- `Shared/ContinentOfCY.Shared/Equipment/`: reusable equipment slot ids and placeholder visual item ids
- `Client/Assets/Scripts/World/EntityPickVolume.cs` and `TargetPicker.cs`: taller entity pick boxes and closest-hit targeting for click and hover
- `Shared/ContinentOfCY.Shared/Combat/`: skill catalog, stance, cooldown floor, range helpers, facing cone and turn, sight checks, firing-stand search, and line-cast helpers
- `Shared/ContinentOfCY.Shared/Presence/PresenceTiming.cs`: default death linger and respawn delay
- `Server/ContinentOfCY.Game/PlayerCombatService.cs` and `CombatAim.cs`: combat lock, chase-to-range, turn-to-target, and skill fire
- `Server/ContinentOfCY.Game/CombatChase.cs` and `ChasePath.cs`: firing-stand chase and wall-aware steering
- `Server/ContinentOfCY.Game/CombatFire.cs`, `ProjectileService.cs`, and `LineFire.cs`: melee delivery, projectile launch, delayed hit, and line-skill path hits
- `Server/ContinentOfCY.Game/CombatSettings.cs`: `ATTACK_COOLDOWN_MS` and `MIN_ATTACK_COOLDOWN_MS`
- `Server/ContinentOfCY.Game/PresenceService.cs`: dummy death linger, unspawn, and respawn
- `Server/ContinentOfCY.Game/PresenceSettings.cs`: `DEATH_LINGER_MS` and `RESPAWN_DELAY_MS`
- `Server/ContinentOfCY.Persistence/GameServerRegistry.cs`: live Game Server registration and heartbeat lookup
- `Server/ContinentOfCY.Game/GameServerKeyStore.cs`: generated persisted Game Server key
- `Server/ContinentOfCY.Game/GameServerHeartbeat.cs`: registration pulse
- `Server/ContinentOfCY.Game/GameServerIdentity.cs`: generated key, name, advertised host, and port
- `Server/ContinentOfCY.Game/JoinService.cs` and `JoinTicket.cs`: consume the enter ticket and keep the account id for session replace
- `Server/ContinentOfCY.Game/SessionExit.cs`: leave, save position, and replace a leftover account or character session
- `Client/Assets/Scripts/App/GameBootstrap.cs`: closes Login and Game Server sockets when the client is destroyed or quit
- `Server/config/spawns/game-1.json`, `game-2.json`, `default.json`, and `stress.json`: per-Game Server maps, spawn points, counts, roam radius, aggro radius, leash radius, home radius, move speed, and enemy attributes
- `Server/ContinentOfCY.Game/Spawns/`: spawn config load, validation, fallback, and live enemy creation
- `Shared/ContinentOfCY.Shared/Pathing/`: walk grid, obstacle catalog, nearest open cell, budgeted A*, line of sight, and string-pulled paths used by players and roaming enemies
- `Server/ContinentOfCY.Game/PlayerMoveBook.cs`, `PlayerMoveService.cs`, and `RoamService.cs`: player hold-to-move state, path following, and idle roam AI
- `Server/ContinentOfCY.Game/AggroService.cs`, `AggroAcquire.cs`, and `AggroCombat.cs`: player-driven aggro, chase, monster swings, leash, and return home
- `Server/ContinentOfCY.Game.Tests/`: aggro, chase, leash, facing, strike, and session detach checks
- `Client/Assets/Scripts/World/MoveStick.cs`, `MoveHold.cs`, and `LocalPath.cs`: mobile Move stick, hold sampling, and client path prediction
- `Server/ContinentOfCY.Game/SpatialHash.cs` and `AoiService.cs`: nearby queries and enter/leave visibility
- `Server/ContinentOfCY.Game/Interest.cs`: Area of Interest enter radius 40 and leave radius 46
- `start-game-server.bat`: starts an extra Game Server from the existing `continentofcy-game` image
- `Client/Assets/Scripts/World/GroundMarks.cs`: grid and posts that make movement visible on the large test map
- `Client/Assets/Scripts/World/PlaceholderWalls.cs`: placeholder cubes for the Shared obstacle boxes
- `Client/Assets/Scripts/World/GroundGoal.cs` and `LocalChase.cs`: wall clicks snap to the nearest open cell, and local chase predicts the same firing stand as the Game Server
- `Client/Assets/Scripts/World/EntityMotion.cs`: local hold-to-move prediction, direct chase prediction, range hold, and remote movement interpolation
- `Client/Assets/Scripts/World/EntityHealthBar.cs`: billboard health bar above non-local entities
- `Client/Assets/Scripts/Combat/`: pooled floating combat text, damage styles, and the Miss-ready event path
- `Client/Assets/Resources/CombatText/`: damage style assets and catalog
- `Client/Assets/Scripts/World/EntityPresence.cs`: placeholder death fall and spawn rise
- `Client/Assets/Scripts/World/EntityNamePlate.cs`: billboard name plate above entities
- `Client/Assets/Scripts/World/NamePlateVisual.cs`: Mu, card, and classic name plate drawing
- `Client/Assets/Scripts/World/NamePlateSettings.cs`: remembered name plate style and size
- `Client/Assets/Scripts/World/NamePlateTracker.cs`: hover, target, and combat name visibility
- `Client/Assets/Resources/PlaceholderLit.mat`: URP Lit material for placeholder ground and characters
- `Client/Assets/Resources/AppearanceCatalog.asset`, `ItemVisualCatalog.asset`, and `CharacterAnimCatalog.asset`: Inspector-expandable presentation catalogs
- `Client/Assets/Resources/PlaceholderTransparent.mat`: transparent URP Lit material for name plate backs
- `Client/Assets/Plugins/Shared/ContinentOfCY.Shared.dll`: Unity copy of Shared

## Runtime

- `docker compose up --build` starts Postgres, Login on 7100, Lorencia-1 on 7201, Lorencia-2 on 7202
- `start-servers.bat` starts the same Docker stack. Optional arguments set `GAME1_NAME` and `GAME2_NAME`.
- `start-game-server.bat NAME PORT` starts another local Game Server from the existing image. The world registers itself and appears in Login.
- Headless bots: set `BOT_COUNT` and `GAME_SERVER_NAME`, then run `Tools/HeadlessClient`
