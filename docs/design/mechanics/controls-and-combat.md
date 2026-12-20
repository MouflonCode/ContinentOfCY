# Controls And Combat

## Intent

Keep Mu 97D-style hold-to-move and click-to-move, and split combat into standard attack and selected skills.

## Rules

- Hold the left mouse button on the ground to move. The character pathfinds toward the point under the cursor for as long as the button stays down. Destinations clamp to the test map bounds of `-100` to `100`. A click on a placeholder wall projects to the ground and walks to the nearest open cell.
- Left-click and release on a ground coordinate to keep walking to that destination after the button comes up. The character pathfinds around placeholder walls and stops on arrival. A later ground click replaces the destination. A click on a living enemy still locks standard attack.
- On mobile, hold the on-screen Move stick to pathfind in that direction. Releasing the stick stops the character. A ground tap walks to that coordinate and keeps going after the finger lifts, the same way a left click and release does. Touch-and-hold on the ground still follows the finger while it stays down.
- The placeholder ground shows a 10-unit grid, a gold post at the origin, green posts at 50 units on each axis, Shared obstacle walls, and a marked town region around the origin so movement, blocked shots, and the later safe zone stay visible on the large map. The grid lines stay thick enough to read while the follow camera moves. Combat stays on in that town mark. See [Safe zone](safe-zone.md).
- The local character starts moving as soon as the click is sent. Other visible entities interpolate between Game Server movement snapshots so travel stays smooth. If a 10 Hz snapshot is late, the remote body coasts briefly instead of freezing and then jumping.
- Hold-to-move and click-to-move follow a string-pulled walk-grid path, so open ground travel stays a straight line instead of stepping through every grid cell.
- The local character stays on the predicted path until the Game Server confirms arrival. Small late snapshots do not pull it backward. After a Move stick release, the character holds that predicted stop until the Game Server catches up or a short settle ends. If the character must snap to a far server position, prediction continues from the nearest remaining waypoint instead of walking back along the old path.
- Left click a living enemy to lock standard attack. Unarmed or melee stance walks into melee range and swings when the shot is clear. Bow stance walks into ranged range and fires arrows from a legal firing point.
- Right click a living enemy to lock the selected skill. Melee skills close in. Weapon-ranged skills and magic spells walk into range with line of sight, then send a projectile or a line beam at the target.
- A targeted attack, including melee, ranged, and spells that are not area skills, turns the character toward the locked target. The swing, shot, or cast waits until the character is facing that target, so a sword, arrow, or bolt cannot leave from the back or side.
- A locked attack needs range and a clear shot. If a wall blocks the target, the character walks to the nearest standable firing point, then attacks. Chase uses direct steering while the line to that stand is walkable, and pathfinds only when the straight walk is blocked. The client predicts that same chase. If no firing cell exists, the lock stays and the character stays put.
- Open ground keeps the earlier direct chase: the local character walks straight toward the target and stops as soon as it can fire.
- One click locks the target. The character keeps attacking on cooldown until the target dies, the target leaves view, the player clicks or holds the ground, uses the Move stick, or clicks a different enemy. Death, unspawn, and later respawn of that same monster end the lock. The character does not chase or attack the respawned body until the player clicks it again.
- A target includes the body plus the health bar and name plate above it, so hovering that overhead area still counts as being over the enemy.
- The skill bar selects Dummy Slash, Dummy Shot, Dummy Bolt, or Dummy Beam. Magic skills need no weapon. See [Skills](skills.md). Walls and line of sight are described in [Obstacles and line of sight](obstacles-and-los.md).
- A HUD stance toggle switches Unarmed, Melee, and Bow until real equipment exists. The toggle writes placeholder MainHand visual ids into the presentation loadout.
- Camera rotate and zoom start off each session. F10 turns that mode on. While it is on, middle-drag rotates the camera and the wheel zooms.
- Each attack skill has a cooldown. Basic attack defaults to 800 ms.
- Attack speed can shorten that cooldown later, but every swing still waits at least the minimum cooldown. The default floor is 250 ms.
- Game Servers read `ATTACK_COOLDOWN_MS` and `MIN_ATTACK_COOLDOWN_MS`. The Game Server rejects swings that arrive before the cooldown ends.
- The camera always follows the local character when the character moves.
- F10 toggles camera rotation and zoom. Each session starts with that mode off so right click stays dedicated to targeting and skills.
- When that mode is on, hold the middle mouse button and drag to rotate the camera around the character, and use the mouse wheel to zoom in and out.
- The Game Server is authoritative for movement, facing, sight, hit chance, damage, attack cooldowns, chase-to-range, and projectile travel.
- A player attack against a monster rolls Attack Success Rate against that monster's Defense Rate for melee and weapon-ranged skills, or against Magic Defense for spells. Until stats exist, players use a slice Attack Success Rate of 60.
- If Attack Success Rate is equal to or lower than the monster evade rate, the attack has a 5% chance to hit. If Attack Success Rate is higher, the Game Server rolls from 0 through Attack Success Rate; a roll equal to or below the evade rate misses, and a higher roll hits.
- A miss deals 0 damage, still spends the attack cooldown, and can pull aggro. The client shows Miss above the target.
- A successful hit subtracts the monster's Defense from skill damage, with a minimum of 1. Defense Rate and Magic Defense only control evasion.
- Nearby monsters aggro, chase, and swing at players. Player HP can reach 0. Death and the return to the safe area follow [Spawn and death](spawn-and-death.md). See [Enemy aggro](enemy-aggro.md).
- A player only sees other players and monsters inside Area of Interest. See [Area of Interest](area-of-interest.md).
- Enemies, other players, and the local character show a health bar above the body. The bar drops as the target takes damage and disappears when the target dies. The HUD also shows the local character's HP.
- Damage you deal appears above the enemy. Damage you take appears above your character. Nearby fights between other players stay silent. See [Floating combat text](floating-combat-text.md).
- A dead dummy or dead player cannot be targeted. Death, unspawn, and respawn follow [Spawn and death](spawn-and-death.md).
- Player and NPC names stay visible above the body. Monster names appear while the cursor is over the monster, while it is the current target, or for a few seconds after combat. Names hide when the entity dies.
- Name plates default to a smaller Mu-like cyan name on a translucent dark plate so the text stays readable. F8 or the HUD Style button cycles Mu, Card, and Classic. The HUD Size button cycles S, M, and L. The client remembers both choices.

## Slice status

Implemented with placeholder characters, configured dummy monsters, and Shared obstacle walls. The test ground has a grid, posts, and walls so travel and blocked shots are visible. Holding the left mouse button, a ground touch, or the mobile Move stick pathfinds the local character along a string-pulled path, with local prediction and remote interpolation. A left click and release, or a ground tap, keeps walking to that coordinate until arrival. Releasing the Move stick stops the walk. Left click locks standard attack. Right click locks the selected skill. The Game Server and the client chase to a firing stand with the same search, the Game Server enforces cooldown, sight, facing, and PvM hit chance for targeted melee, ranged attacks, and spells, projectile damage lands when the shot arrives, and a miss shows Miss with no HP loss. The dummy, other entities, and the local character show a health bar that drops with damage. Damage you deal appears above the enemy, and damage you take appears above your character. Nearby dummies chase and hit the player, and the HUD shows local HP. Killing the dummy shows a visible death, then unspawn, then respawn. The attack lock ends on that death, so the respawned dummy is not chased until the player clicks it again. A player who reaches 0 HP dies in place, nearby clients see the death animation, and after the linger the player returns to a random walkable point in the town safe area with full health. Player names stay visible. The dummy name appears on hover, after a target lock, or after a hit. Name plates use the smaller Mu-like cyan name on a translucent dark plate by default, and the player can change style and size. The camera always follows the character. F10 enables middle-drag rotate and wheel zoom.
