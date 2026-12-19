# Enemy Aggro

## Intent

Let monsters notice a nearby player, close in, and attack, then drop the chase and walk home when the player flees. Keep that AI cheap enough for thousands of monsters and players.

## Rules

- A living idle monster aggroes the nearest living player within 10 units.
- Hitting a monster also pulls it onto the attacker when that player is within leash range. A monster that is already walking home ignores new pulls until it arrives.
- While chasing, the monster walks toward the player's current position at the same speed as players. The live test map is fully walkable, so chase and return use direct steering instead of a path search.
- When the monster is within melee range, it stops and swings on the same attack cooldown as players. Damage is `baseAttack * damageRate` from the spawn file, at least 1 when that product is positive.
- Player HP in this slice cannot fall below 1. Full player death comes later.
- The monster de-aggroes when the player is farther than 18 units away, when the monster is farther than 24 units from its spawn, or when the target is gone. It then walks back to its spawn point.
- After arriving near spawn, the monster becomes idle again and may roam.
- Death, unspawn, and respawn clear aggro. See [Spawn and death](spawn-and-death.md).
- Idle roaming stays as described in [Enemy roaming](enemy-roaming.md). A chasing or returning monster does not pick roam destinations.

## Scale

- Aggro acquisition starts from players. Each living player queries the spatial hash for monsters inside aggro range. Idle monsters far from every player do no aggro work.
- Only chasing or returning monsters stay on a busy list. Per-tick chase work is proportional to that busy set, not to every monster in the world.
- Chase and return do not run A*. Roam path searches stay staggered and budgeted.
- Nearby queries reuse the existing spatial hash. Lists and busy sets are kept and cleared instead of allocated each tick.
- Combat events from monster swings go only to sessions that know the monster or the player.

## Slice status

Implemented on the Game Server. Spawn files give dummies a non-zero base attack so nearby players get chased and hit. The local HUD and health bar show player HP.
