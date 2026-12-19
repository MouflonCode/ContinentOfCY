# Changelog

## 2026-12-19

- Game Servers can be added without rebuilding code. Login now loads `Server/config/game-servers.json`, `GAME{id}_NAME` still overrides names, extra local worlds start with `start-game-server.bat` from the existing game image, and a new Game Server id falls back to `config/spawns/default.json`. The Unity Game Server list scrolls. Auto-register stays a later follow-up.
- Game Server names are configurable, and `start-servers.bat` starts the Docker stack manually. Login reads `GAME1_NAME` and `GAME2_NAME` in `GameServerCatalog`, and each Game Server still reads `GAME_SERVER_NAME`.
- Enemy spawn points and difficulty are now configurable per Game Server. Each server loads one JSON file that lists maps, coordinates, counts, and enemy attributes such as level and health. Lorencia-1 keeps the original Dummy, Lorencia-2 uses a different layout, and `Server/ContinentOfCY.Game/Spawns/` loads and validates the file at startup. Live enemies are created only for hosted maps, with a cap of 256.
- Dummy death is now visible. The Game Server keeps the corpse for a linger, unspawns it, then respawns it at the spawn point. Shared timing lives in `Shared/ContinentOfCY.Shared/Presence/`, the lifecycle ticks in `PresenceService`, and the client plays a placeholder fall and spawn-in in `EntityPresence`. This is the spawn and death path later enemies will reuse.
- Attacks now have a configurable cooldown. Holding right click over an enemy repeats basic attack, the Game Server rejects swings that arrive too soon, and `ATTACK_COOLDOWN_MS` plus `MIN_ATTACK_COOLDOWN_MS` set the interval and the attack-speed floor. Shared timing lives in `Shared/ContinentOfCY.Shared/Combat/`, server checks live in `AttackService`, and the client paces holds in `AttackHold`.
- Name plates now use smaller text and a translucent dark plate behind the name so the label stays readable without dominating the character. `NamePlateThemes` shrinks the default size, and `PlaceholderLook.ApplyTransparent` draws the plate with `Client/Assets/Resources/PlaceholderTransparent.mat`.
- Name plates now default to a Mu-like floating cyan name with a dark outline, matching the reference look. Card and Classic remain optional styles, and size can still be changed. Existing plates rebuild when the style changes.
- Name plates now sit above characters. Player and NPC names stay visible. Monster names appear on hover, while targeted, or for a few seconds after combat. `Client/Assets/Scripts/World/EntityNamePlate.cs` draws the billboard text, and `NamePlateTracker` applies the visibility rules.
- Enemies and other targets now show a world health bar above the body. `Client/Assets/Scripts/World/EntityHealthBar.cs` fills from spawn HP and shrinks on combat events. The bar hides when the target dies and returns when the dummy respawns.
- Local movement no longer rubberbands after arriving or attacking. The client keeps predicting until the Game Server confirms arrival, ignores small late local snapshots, and remote interpolation holds at the latest snapshot instead of overshooting. Dummy respawn also restores the placeholder scale.
- Movement is now smooth on the client. `Client/Assets/Scripts/World/EntityMotion.cs` interpolates remote entities between Game Server snapshots and predicts the local character immediately after a click. The Game Server tick in `Server/ContinentOfCY.Game/GameLoop.cs` now runs at 20 Hz and uses elapsed time so movement speed stays stable.
- Camera follow now stays on while the character moves. F10 toggles right-drag rotate and wheel zoom instead of unlocking the camera.
- Player builds now assign a URP Lit material from `Client/Assets/Resources/PlaceholderLit.mat` to the ground and placeholder characters. Runtime primitives were using the built-in default shader, which stripped to magenta and hid the character.
- Added a Mu-style follow camera in `Client/Assets/Scripts/World/FollowCamera.cs`. The camera tracks the local character, right-drag rotates, the wheel zooms, and F10 toggles follow. A short right click still attacks so combat stays on the same button.
- Characters now persist on the account instead of a single Game Server. Login lists the full roster after any Game Server is chosen, enter-world tickets still bind to the selected world, and existing databases drop `Characters.GameServerId` while keeping unique character names.
- Moved the Unity project into `Client/` and published the repo to `MouflonCode/ContinentOfCY`.
- Added CodeScene MCP config, AGENTS.md, and always-on Cursor rules.
- Added memory and design documentation.
- Implemented Shared binary protocol, Login Server, two Game Servers, PostgreSQL persistence, Docker Compose, and headless bots.
- Implemented the Unity vertical slice: login, Game Server select, character create, test map, click-to-move, right-click attack, and local chat.
- Split duplicated Shared and Login handlers so scored C# files meet the 9.5 Code Health gate.
