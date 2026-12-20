# Area Of Interest

## Intent

Show each player only the nearby players, monsters, and later NPCs, so one Game Server can hold thousands of entities without sending the whole world.

## Rules

- The Game Server owns visibility. Clients create a body on `EntitySpawn` and destroy it on `EntityDespawn`.
- Area of Interest uses a spatial hash. Cell size is 10 units. Enter and leave stay circular: 40 units to enter, 46 units to leave.
- Visibility updates on cell events, join, leave, monster unspawn, and respawn. Idle sessions keep a cheap leave check so bodies do not flicker at the 40/46 edge. Same-cell motion can still spawn or despawn when distance crosses those radii.
- An entity enters a player's view at 40 units and leaves at 46 units so bodies do not flicker at the edge.
- Join sends the current nearby present set. Walking later can spawn entities that enter view and despawn entities that leave.
- A viewer sees at most 64 other players whose bodies are in the safe zone. Field players stay uncapped and still use enter 40 / leave 46. A field player at the gate also sees at most 64 town players, plus nearby field players and monsters. Town viewers still see nearby field players and monsters under normal Area of Interest. Already visible town players stay while they remain inside leave radius and still in town. Remaining town slots fill with the nearest unknown town players inside enter radius. Ranking skip applies when town slots are full, not when total nearby players are high. If a known player walks from town into the field, they become a field body and no longer occupy a town slot. If a known field player walks into town, they become a town body and the town cap applies. The current combat lock target stays visible if it is still inside leave radius. Monsters do not count against the town cap. See [Safe zone](safe-zone.md).
- A player who enters view while a corpse is lingering sees the body. A player who enters view while the monster is unspawned sees it only after it respawns.
- Movement and combat packets go only to sessions that currently know the origin. The mover still receives their own move.
- The local player, the combat lock target, and stop snapshots replicate every tick. Town movers within 8 units also replicate every tick. Other known town movers replicate every 2 ticks, 10 Hz. Field movers keep the 16-unit full-rate rule: within 16 units every tick, farther every 2 ticks. The client interpolates those snapshots.
- The Game Server enqueues those nearby packets during the tick and flushes one write per session.
- Attacks succeed only if the target is present, in range, and inside the attacker's Area of Interest.
- Player leave despawns that character only to observers who knew them. Closing the client, or entering with another character on the same account, counts as leave.
- Chat stays local to every session on that Game Server.
- Per-player work stays proportional to nearby entities. The live enemy cap is 4096.

## Slice status

Implemented on the Game Server with event-driven enter and leave spawn/despawn, a 10-unit spatial-hash cell, reverse observer lists, distance-based move rate, and a 64-player town visibility cap. Town full-rate radius is 8 units so packed town crowds can send farther known movers at 10 Hz. Field full-rate radius stays 16 units. Field players stay uncapped. Idle packed crowds skip the full per-session nearby rebuild. A session with 64 known town players skips unknown-town ranking. Spawn, despawn, move, and combat packets enqueue into the session outbox and leave in one flush. Optional `TICK_STATS` lines report AOI sync, move enqueue, and flush milliseconds. The Unity client keeps showing whatever the server sends and drops a body when `EntityDespawn` arrives.
