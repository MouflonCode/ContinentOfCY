# Obstacles And Line Of Sight

## Intent

Make placeholder walls real on the shared walk grid so movement, chase, and attacks all respect the same blocked cells. A locked attack needs range and a clear shot. If a wall blocks the target, the character walks to a standable firing point, then attacks.

## Rules

- Obstacle truth lives in Shared. The test map catalog lists axis-aligned boxes. Every `WalkGrid` instance marks the covered cells blocked.
- A cell is walkable only when it is in bounds and not blocked. Unity, the Game Server, and Game tests load that same catalog.
- Placeholder cubes are the visible stand-in for those boxes. They are not a second collision map.
- `GridSight` samples the walk grid. A shot, melee swing, or monster strike needs a clear line as well as range.
- If the attacker already has range and sight, the character stands and attacks.
- Otherwise Shared `AttackStand` picks the nearest walkable cell inside skill range that still has line of sight to the target. The Game Server and the client use that same stand point.
- Direct steering stays on while the straight line to the stand cell is walkable. Pathfinding turns on only when that line or the shot is blocked.
- If no firing cell exists, the lock stays and the character stays put.
- Hold-to-move and click-to-move still pathfind. A click on a wall projects to the ground and walks to the nearest open cell.
- Spawn points that sit inside a wall snap to the nearest open cell. If no open cell exists, Game Server startup fails.
- Homing arrows and bolts keep travel-time damage. They launch only from a legal firing point. Wall collision for homing shots comes later.
- Line skills are a separate delivery. See [Skills](skills.md).

## Test map walls

Lorencia-1 draws three placeholder walls from the Shared catalog, including one between the start area and the Dummy at `(4, 4)`.

## Slice status

Implemented with Shared obstacle boxes, blocked walk-grid cells, sight checks, firing-stand chase, monster pathing around walls, click-to-open-cell, and placeholder cubes.
