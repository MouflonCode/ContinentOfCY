# Area Of Interest

## Intent

Show each player only the nearby players, monsters, and later NPCs, so one Game Server can hold thousands of entities without sending the whole world.

## Rules

- The Game Server owns visibility. Clients create a body on `EntitySpawn` and destroy it on `EntityDespawn`.
- Area of Interest uses a spatial hash. Cell size is 10 units. Enter and leave stay circular. Radius follows the target body: a town player uses enter 22 / leave 26 for every viewer, and a field player or monster uses enter 40 / leave 46. Walking across the town edge switches that body between the two radii.
- Visibility updates on cell events, join, leave, monster unspawn, and respawn. Leave checks run every tick so bodies do not stay past the leave edge. Woken sessions rebuild enter, town fill, and closer-player swap every 2 ticks. Same-cell motion can still spawn or despawn when distance crosses those radii.
- Enter queries still search the field leave radius of 46, then each body is filtered with its own leave radius. During a tick, viewers in the same hash cell share one enter scan from the cell center, padded by one cell so the later leave filter still sees every candidate. A moving town player wakes viewers inside 26. A moving field player or monster wakes viewers inside 46. Movers in the same cell and leave radius share that wake scan.
- Join sends the current nearby present set. Walking later can spawn entities that enter view and despawn entities that leave.
- A viewer sees at most 64 other players whose bodies are in the safe zone. Field players stay uncapped. A field player at the gate also sees at most 64 town players, plus nearby field players and monsters. Town viewers still see nearby field players and monsters. Already visible town players stay while they remain inside that body's leave radius and still in town. Remaining town slots fill with the nearest unknown town players inside that body's enter radius. When town slots are full, a closer unknown town player inside enter 22 replaces the farthest unpinned known town player. If a known player walks from town into the field, they become a field body, use field radii, and no longer occupy a town slot. If a known field player walks into town, they become a town body, use town radii, and the town cap applies. The current combat lock target stays visible if it is still inside its leave radius. Monsters do not count against the town cap. See [Safe zone](safe-zone.md).
- A player who enters view while a corpse is lingering sees the body. A player who enters view while the monster is unspawned sees it only after it respawns.
- Movement and combat packets go only to sessions that currently know the origin. The mover still receives their own move.
- The local player, the combat lock target, and stop snapshots replicate every tick. Town movers within 8 units also replicate every tick. Other known town movers replicate every 2 ticks, 10 Hz. Field movers keep the 16-unit full-rate rule: within 16 units every tick, farther every 2 ticks. The client interpolates those snapshots.
- The Game Server enqueues those nearby packets during the tick and flushes one write per session that has pending frames.
- Attacks succeed only if the target is present, in range, and inside the attacker's Area of Interest enter radius for that target body. A town target outside 22 cannot stay locked.
- Player leave despawns that character only to observers who knew them. Closing the client, or entering with another character on the same account, counts as leave.
- Nearby Say uses the speaker's Area of Interest leave radius. Post still reaches every session on that Game Server. Whisper reaches one named character on that Game Server.
- Per-player work stays proportional to nearby entities. The live enemy cap is 4096.

## Slice status

Implemented on the Game Server with event-driven enter and leave spawn/despawn, a 10-unit spatial-hash cell, reverse observer lists, distance-based move rate, a 64-player town visibility cap, a per-sync entity and lock-pin snapshot, cell-shared wake and tick enter scans, wake radius that follows the moving body, and a 2-tick enter rebuild. Town players use enter 22 / leave 26. Field players and monsters keep enter 40 / leave 46. Town full-rate radius is 8 units so packed town crowds can send farther known movers at 10 Hz. Field full-rate radius stays 16 units. Field players stay uncapped. Idle packed crowds skip the full per-session nearby rebuild. A session with 64 known town players skips unknown-town ranking and instead swaps in a closer hidden town player when one is inside enter 22. Spawn, despawn, move, and combat packets enqueue into the session outbox and leave in one flush. Optional `TICK_STATS` lines report AOI sync, move enqueue, and flush milliseconds. The Unity client keeps showing whatever the server sends and drops a body when `EntityDespawn` arrives.
