# Enemy Roaming

## Intent

Let spawned enemies wander near home while idle, and keep that walk cheap enough for thousands of monsters.

## Rules

- A spawn point sets `roamRadius`. `radius` stays the placement spread used when `count` is greater than 1.
- `roamRadius = 0` keeps the enemy standing still while idle.
- A living present idle enemy with a roam radius picks a random point inside that radius of its spawn, pathfinds there on the walk grid, and follows the waypoints at the same speed as players.
- Think times are staggered by entity id so monsters do not all repath on the same tick. Each tick also caps how many path searches may run.
- The walk grid covers the live test map. Shared obstacle boxes mark blocked cells. A cell is walkable only when it is in bounds and not blocked. See [Obstacles and line of sight](obstacles-and-los.md).
- Path search is budgeted 8-direction A*. Equal-cost steps prefer the straighter line so long diagonal walks still finish inside the budget. A failed search leaves the enemy in place until the next think.
- Death stops roaming. After respawn the enemy returns to its spawn point and may roam again.
- A chasing or returning monster does not roam. See [Enemy aggro](enemy-aggro.md).
- Players use the same walk grid. Holding move pathfinds toward the current destination, and release stops the walk. Destinations clamp to the map bounds. A blocked destination snaps to the nearest open cell. Found paths are string-pulled, so a fully walkable stretch becomes a straight line.

## Slice status

Implemented for configured enemies on the enlarged test map. Default spawn files give camps a roam radius so idle dummies walk near home. Placeholder walls block roam goals that land inside a wall, and path search walks around those cells.
