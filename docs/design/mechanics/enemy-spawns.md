# Enemy Spawns

## Intent

Let each Game Server decide where enemies appear and how hard they are, without a separate spawn process or a file per map.

## Rules

- Each Game Server loads one JSON spawn file at process start. Restart applies edits.
- That file lists every map on the server. Spawn points live under their map.
- `SPAWN_CONFIG` selects the file. If it is unset, the Game Server loads `config/spawns/game-{GAME_SERVER_ID}.json` when that file exists, otherwise `config/spawns/default.json`.
- A spawn point sets map, coordinates, enemy count, optional spread radius, and enemy attributes: name, level, max HP, base attack, and damage rate.
- The Game Server parses the file once, keeps a compact catalog, and creates live enemies only for maps the process currently hosts.
- This slice hosts the `test` map. Other map entries may be stored as definitions until those maps exist.
- Live enemy count on a Game Server cannot exceed 256.
- A missing `SPAWN_CONFIG` file, a missing `default.json` after fallback, invalid JSON, a missing `test` map, or invalid values fail Game Server startup.
- Spawned enemies stay passive. Player damage stays the current basic attack. Base attack and damage rate are stored for later enemy AI.
- Death, unspawn, and respawn still follow [Spawn and death](spawn-and-death.md). A killed enemy returns at its own spawn position with full configured HP.
- Game traffic stays binary. Spawn JSON is server config only.

## Slice status

Implemented with `Server/config/spawns/game-1.json`, `game-2.json`, and `default.json`. Lorencia-1 keeps the original Dummy at `(4, 4)` with 80 HP. Lorencia-2 spawns two level 2 Dummies near `(6, -3)` with 120 HP. A new Game Server id uses `default.json` until it gets its own spawn file.
