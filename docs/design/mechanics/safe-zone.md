# Safe Zone

## Intent

Mark a placeholder town region on the same test map so town visibility rules have a shared place to live. The region is visible on the Unity ground. Combat stays on. Town bodies use the 64-player visibility cap. Field bodies stay uncapped.

## Rules

- The safe zone is an in-map region, not a separate town map or instance.
- Shared `TownBounds` owns the placeholder square. X and Z both run from `-24` to `24`, inclusive. The origin is inside. The live test map still spans `-100` to `100`.
- Unity and the Game Server read those same bounds. The Game Server can query whether a point or entity is inside with `SafeZone`.
- The Unity test map draws a cheap ground pad and gold border from those bounds so the region stays readable next to the existing grid, posts, and walls.
- Combat stays on inside the placeholder town. Attacks, aggro, and dummy fights still work there.
- A viewer sees at most 64 other players whose bodies are inside the safe zone. Field players stay uncapped.
- A field player at the gate also sees at most 64 town players, plus nearby field players and monsters.
- Town viewers still see nearby field players and monsters under normal Area of Interest.
- Walking across the town edge updates town versus field cap membership. See [Area of Interest](area-of-interest.md).
- Town movers within 8 units, self, lock target, and stop snapshots replicate every tick. Other known town movers replicate at 10 Hz. Field movers keep the 16-unit full-rate rule.
- Combat-off, NPCs, shops, and town art stay later.

## Slice status

Implemented as Shared town bounds, a Game Server inside query, a Unity ground mark, a town-only 64-player visibility cap, and an 8-unit town full-rate move radius. Combat stays on. Field visibility stays uncapped. Field movers keep the 16-unit full-rate rule.
