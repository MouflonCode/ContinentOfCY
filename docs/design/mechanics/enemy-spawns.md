# Enemy Spawns

## Intent

Let each Game Server decide where enemies appear and how hard they are, without a separate spawn process or a file per map.

## Rules

- Each Game Server loads one JSON spawn file at process start and watches that file while the world runs.
- That file lists every map on the server. Spawn points live under their map.
- The Game Server config `spawnConfig` selects the file. `SPAWN_CONFIG` still overrides that path when it is set. If neither is set, the Game Server loads `config/spawns/default.json`.
- A valid spawn edit reloads on the next tick. Current monsters leave, the new catalog spawns, and player sessions stay. Nearby clients see the old monsters despawn and the new ones appear.
- A spawn point sets map, coordinates, enemy count, optional spread radius, roam radius, and enemy attributes: name, level, max HP, max MP, base attack, damage rate, defense, defense rate, magic defense, item rate, money rate, aggro radius, leash radius, home radius, and move speed.
- Defense is subtracted from a successful player hit. Defense Rate is the melee and weapon-ranged evade chance. Magic Defense is the spell evade chance. Item Rate and Money Rate are stored for later drop rolls. Max MP is stored and restored on respawn.
- The Game Server parses the file once, keeps a compact catalog, and creates live enemies only for maps the process currently hosts.
- This slice hosts the `test` map. Other map entries may be stored as definitions until those maps exist.
- The live test map spans `-100` to `100` on X and Z.
- Live enemy count on a Game Server cannot exceed 4096.
- A missing spawn file, a missing `default.json` after fallback, invalid JSON, a missing `test` map, or invalid values fail Game Server startup.
- The same spawn errors during a live reload keep the previous monsters and log the skip.
- Idle spawned enemies roam inside `roamRadius`. See [Enemy roaming](enemy-roaming.md). Nearby players pull aggro from `aggroRadius`, chase at `moveSpeed`, and swing with `baseAttack` and `damageRate`. See [Enemy aggro](enemy-aggro.md). Player hits use Attack Success Rate against Defense Rate or Magic Defense, then subtract Defense. See [Controls and combat](controls-and-combat.md).
- Death, unspawn, and respawn still follow [Spawn and death](spawn-and-death.md). A killed enemy returns at its own spawn position with full configured HP.
- Enemy `level` is the kill-experience input. See [Experience](experience.md).
- Game traffic stays binary. Spawn JSON is server config only.

## Slice status

Implemented with `Server/config/spawns/game-1.json`, `game-2.json`, `default.json`, and `stress.json`. Compose bind-mounts `Server/config`, so a spawn edit on the host reloads on the matching Game Server. Lorencia-1 keeps the original Dummy at `(4, 4)` with 80 HP, 20 MP, Defense 2, Defense Rate 5, and Magic Defense 4, and adds distant camps so Area of Interest can hide them. Lorencia-2 spawns level 2 Dummies near `(6, -3)` plus north and south camps, with higher HP, MP, Defense, and evade rates. A new Game Server uses `config/default.json` and `spawns/default.json` until its config names another spawn file. `stress.json` loads thousands of roaming enemies for load checks.
