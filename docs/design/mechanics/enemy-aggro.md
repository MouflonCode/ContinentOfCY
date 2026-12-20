# Enemy Aggro

## Intent

Let monsters notice a nearby player, close in, and attack, then drop the chase and walk home when the player flees. Keep that AI cheap enough for thousands of monsters and players, and keep chase pressure tunable so a pack does not pin the player with no chance to fight or flee.

## Rules

- Each spawn enemy sets `aggroRadius`, `leashRadius`, `homeRadius`, and `moveSpeed`. Omitted values use defaults: aggro 6, leash 12, home 16, and move speed 3.5. Players walk at 6 and can run at 9 in the field, so a default dummy is slower than the player.
- A living idle monster aggroes the nearest living player within its `aggroRadius`. `aggroRadius` cannot exceed the Area of Interest enter radius of 40.
- `leashRadius` must be at least `aggroRadius`. `homeRadius` must be at least `leashRadius`.
- Hitting a monster, including a miss, also pulls it onto the attacker when that player is within that monster's leash range. A monster that is already walking home ignores new pulls until it arrives.
- While chasing, the monster walks toward the player's current position at its `moveSpeed`. Direct steering stays on while the straight line is walkable. If a wall blocks that line, the monster pathfinds with the same budgeted walk-grid search used for roaming.
- When the monster is within melee range and has line of sight, it stops, turns toward the player, and swings on the same attack cooldown as players. A swing waits until the monster is facing the player. A thin wall blocks the swing. Damage is `baseAttack * damageRate` from the spawn file, at least 1 when that product is positive.
- Player HP can reach 0. A dead player is no longer a living target, so chasing monsters drop and return. Death and the safe-area return follow [Spawn and death](spawn-and-death.md).
- The monster de-aggroes when the player is farther than its `leashRadius`, when the monster is farther than its `homeRadius` from spawn, or when the target is gone. It then walks back to its spawn point, pathfinding around walls when the straight return line is blocked.
- After arriving near spawn, the monster becomes idle again and may roam.
- Death, unspawn, and respawn clear aggro. See [Spawn and death](spawn-and-death.md).
- Idle roaming stays as described in [Enemy roaming](enemy-roaming.md). A chasing or returning monster does not pick roam destinations.

## Scale

- Aggro acquisition starts from players. Each living player queries the spatial hash for monsters inside the world's largest `aggroRadius`. Each monster then accepts the pull only if the player is inside its own radius. Idle monsters far from every player do no aggro work.
- Only chasing or returning monsters stay on a busy list. Per-tick chase work is proportional to that busy set, not to every monster in the world.
- Chase and return steer directly on open ground and run a budgeted path search only when the straight line is blocked. Roam path searches stay staggered and budgeted.
- Nearby queries reuse the existing spatial hash. Lists and busy sets are kept and cleared instead of allocated each tick.
- Combat events from monster swings go only to sessions that know the monster or the player.

## Slice status

Implemented on the Game Server. Spawn files give dummies a non-zero base attack, a 6-unit aggro radius, and a 3.5 walk speed so a nearby pack can be fought or fled. The local HUD and health bar show player HP. A pack can kill the player, after which the player returns to the town safe area.
