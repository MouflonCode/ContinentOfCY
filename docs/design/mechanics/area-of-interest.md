# Area Of Interest

## Intent

Show each player only the nearby players, monsters, and later NPCs, so one Game Server can hold thousands of entities without sending the whole world.

## Rules

- The Game Server owns visibility. Clients create a body on `EntitySpawn` and destroy it on `EntityDespawn`.
- Area of Interest uses a spatial hash. Cell size matches the enter radius.
- An entity enters a player's view at 40 units and leaves at 46 units so bodies do not flicker at the edge.
- Join sends the current nearby present set. Walking later can spawn entities that enter view and despawn entities that leave.
- A player who enters view while a corpse is lingering sees the body. A player who enters view while the monster is unspawned sees it only after it respawns.
- Movement and combat packets go only to sessions that currently know the origin. The mover still receives their own move.
- The Game Server enqueues those nearby packets during the tick and flushes one write per session. Packed towns still send every nearby update.
- Attacks succeed only if the target is present, in range, and inside the attacker's Area of Interest.
- Player leave despawns that character only to observers who knew them. Closing the client, or entering with another character on the same account, counts as leave.
- Chat stays local to every session on that Game Server.
- Per-player work stays proportional to nearby entities. The live enemy cap is 4096.

## Slice status

Implemented on the Game Server with enter and leave spawn/despawn. Spawn, despawn, move, and combat packets enqueue into the session outbox and leave in one flush. The Unity client keeps showing whatever the server sends and drops a body when `EntityDespawn` arrives.
