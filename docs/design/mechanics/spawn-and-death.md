# Spawn And Death

## Intent

Make monster death and return visible, keep that lifecycle reusable for later enemies, and return a dead player to the nearest safe area with full health.

## Rules

- The Game Server owns spawn, death, unspawn, and respawn. Clients only present what the server broadcasts.
- When a monster reaches 0 HP, it dies in place. The body stays visible for the death linger so the kill can be seen.
- After the linger, the Game Server unspawns the body with `EntityDespawn`.
- After the respawn delay, counted from death, the monster spawns again at its spawn point with full HP and full MP using `EntitySpawn`.
- Spawn points, counts, and enemy attributes come from the Game Server spawn file. A live spawn reload replaces the current monsters and keeps player sessions. See [Enemy spawns](enemy-spawns.md).
- Default timings are 2000 ms linger and 5000 ms respawn. Game Servers read `deathLingerMs` and `respawnDelayMs` from the live config file. `DEATH_LINGER_MS` and `RESPAWN_DELAY_MS` remain startup fallbacks. Respawn delay cannot be shorter than linger. A live timing edit applies to later death and respawn checks.
- Dead or unspawned monsters cannot be targeted or damaged.
- When a monster dies, the Game Server awards experience from that kill. See [Experience](experience.md).
- A player attack lock ends when the locked monster dies or unspawns. Respawn uses the same entity id, and that returning monster is a new living body. The previous lock does not resume, so the character stays put until the player clicks the monster again.
- Death, unspawn, and respawn clear monster aggro and chase. After respawn the enemy is idle at its spawn point.
- A player who enters view while the corpse is lingering sees the body. A player who enters view while the monster is unspawned sees it only after it respawns. Visibility follows [Area of Interest](area-of-interest.md).
- The client plays a placeholder death: the body falls, darkens, and stops being targetable. After unspawn it disappears. On spawn it rises into place. Later death and spawn animations replace this placeholder without changing the server lifecycle.
- The dummy uses this same lifecycle so later enemies can reuse spawn, death, unspawn, and respawn.
- When a player reaches 0 HP, that player dies in place. Nearby connected clients see the same placeholder death animation from the combat HP update.
- A dead player cannot move, attack, or be targeted. Monsters drop that chase. The corpse stays visible for `DEATH_LINGER_MS`.
- After the linger, the Game Server transports the player to the nearest safe area with full HP. The current safe area is the placeholder town. The return point is a random walkable coordinate inside that town, so respawned players do not stack on one spawn. See [Safe zone](safe-zone.md).
- Nearby clients receive an `EntitySpawn` refresh and a move snapshot so the body stands up at the safe-area spawn. Area of Interest then despawns the body for viewers who no longer see it and spawns it for viewers near the return point.
- The local client stops input while dead, snaps to the return point, restores the HUD HP, and plays the spawn-in. Leaving while dead saves a random walkable town point, so the next enter does not resume at the corpse.

## Slice status

Implemented for configured enemies on the test map. Killing one shows a visible death, awards experience to the killer, the body lingers, then unspawns, then it respawns at its spawn point with a short spawn-in. The player attack lock ends on death or unspawn, so the respawned monster is not chased until it is clicked again. Walking out of Area of Interest hides the body; walking back shows the current live or lingering state. Player death is also implemented: HP can reach 0, nearby clients see the death animation, and after the linger the player returns to a random walkable point in the town safe area with full health.
