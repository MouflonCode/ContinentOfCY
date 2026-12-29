# Safe Zone

## Intent

Mark a placeholder town region on the same test map so town visibility rules have a shared place to live. The region is visible on the Unity ground. Combat stays on. Town bodies use the 64-player visibility cap and enter 22 / leave 26. Field bodies stay uncapped and keep enter 40 / leave 46.

## Rules

- The safe zone is an in-map region, not a separate town map or instance.
- Shared `TownBounds` owns the placeholder square. X and Z both run from `-24` to `24`, inclusive. The origin is inside. The live test map still spans `-100` to `100`.
- Unity and the Game Server read those same bounds. The Game Server can query whether a point or entity is inside with `SafeZone`.
- The Unity test map draws a cheap ground pad and gold border from those bounds so the region stays readable next to the existing grid, posts, and walls.
- Combat stays on inside the placeholder town. Attacks, aggro, and dummy fights still work there.
- Players walk inside the safe zone. Outside the safe zone they start walking, then run after 1.5 seconds of continuous movement. Stopping, or walking back into town, ends the run. See [Controls and combat](controls-and-combat.md).
- A viewer sees at most 64 other players whose bodies are inside the safe zone. Field players stay uncapped.
- A town player uses enter 22 / leave 26 for every viewer. A field player uses enter 40 / leave 46. Radius follows the target body, so a town viewer can still see a field player at 30 while hiding a town player at 30.
- A field player at the gate also sees at most 64 town players, plus nearby field players and monsters.
- Town viewers still see nearby field players and monsters under those field radii.
- Walking across the town edge updates town versus field cap membership and switches that body between the town and field radii. See [Area of Interest](area-of-interest.md).
- When town slots are full, a closer unknown town player inside enter 22 replaces the farthest unpinned known town player.
- Town movers within 8 units, self, lock target, and stop snapshots replicate every tick. Other known town movers replicate at 10 Hz. Field movers keep the 16-unit full-rate rule.
- The placeholder town is the current safe area for player death. After the death linger, the Game Server returns the player to a random walkable coordinate inside that town with full HP. Later towns can become additional safe areas, and death will pick the nearest one.
- Later class trainers, Talent Reset, and Class Reset require the character to stand inside these town bounds, out of combat, untargeted, and alive. See [Classes](classes.md).
- Combat-off, NPCs, shops, and town art stay later.

## Slice status

Implemented as Shared town bounds, a Game Server inside query, a Unity ground mark, a town-only 64-player visibility cap, town enter 22 / leave 26, an 8-unit town full-rate move radius, and town walk versus field walk-then-run. Combat stays on. Field visibility stays uncapped at enter 40 / leave 46. Field movers keep the 16-unit full-rate rule. Player death returns the character to a random walkable point inside the town with full health.
