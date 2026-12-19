# Controls And Combat

## Intent

Keep Mu 97D-style controls.

## Rules

- Hold the left mouse button on the ground to move. The character pathfinds toward the point under the cursor for as long as the button stays down, and stops when the button is released. Destinations clamp to the test map bounds of `-100` to `100`.
- On mobile, hold the on-screen Move stick to pathfind in that direction. Releasing the stick stops the character. Touch-and-hold on the ground works the same way as holding the left mouse button.
- The placeholder ground shows a 10-unit grid, a gold post at the origin, and green posts at 50 units on each axis so movement stays visible on the large map.
- The local character starts moving as soon as the click is sent. Other visible entities interpolate between Game Server movement snapshots so travel stays smooth.
- The local character stays on the predicted path until the Game Server confirms arrival. Small late snapshots do not pull it backward. If the character must snap to a far server position, prediction continues from the nearest remaining waypoint instead of walking back along the old path.
- Right click uses the currently selected skill on the target under the cursor.
- A target includes the body plus the health bar and name plate above it, so hovering that overhead area still counts as being over the enemy.
- Holding the right mouse button over an enemy keeps using a repeating skill, such as basic melee attack. Area skills fire once per press. Right click stays the attack button even if the mouse moves.
- Camera rotate and zoom start off each session. F10 turns that mode on. While it is on, middle-drag rotates the camera and the wheel zooms.
- Each attack skill has a cooldown. Basic attack defaults to 800 ms.
- Attack speed can shorten that cooldown later, but every swing still waits at least the minimum cooldown. The default floor is 250 ms.
- Game Servers read `ATTACK_COOLDOWN_MS` and `MIN_ATTACK_COOLDOWN_MS`. The Game Server rejects swings that arrive before the cooldown ends.
- The camera always follows the local character when the character moves.
- F10 toggles camera rotation and zoom. Each session starts with that mode off so right click stays dedicated to targeting and attack.
- When that mode is on, hold the middle mouse button and drag to rotate the camera around the character, and use the mouse wheel to zoom in and out.
- The vertical slice ships one selected skill: basic attack.
- The Game Server is authoritative for movement, damage, and attack cooldowns.
- Nearby monsters aggro, chase, and swing at players. Player HP cannot fall below 1 in this slice. See [Enemy aggro](enemy-aggro.md).
- A player only sees other players and monsters inside Area of Interest. See [Area of Interest](area-of-interest.md).
- Enemies, other players, and the local character show a health bar above the body. The bar drops as the target takes damage and disappears when the target dies. The HUD also shows the local character's HP.
- Damage you deal appears above the enemy. Damage you take appears above your character. Nearby fights between other players stay silent. See [Floating combat text](floating-combat-text.md).
- A dead dummy cannot be targeted. Death, unspawn, and respawn follow [Spawn and death](spawn-and-death.md).
- Player and NPC names stay visible above the body. Monster names appear while the cursor is over the monster, while it is the current target, or for a few seconds after combat. Names hide when the entity dies.
- Name plates default to a smaller Mu-like cyan name on a translucent dark plate so the text stays readable. F8 or the HUD Style button cycles Mu, Card, and Classic. The HUD Size button cycles S, M, and L. The client remembers both choices.

## Slice status

Implemented with placeholder characters and configured dummy monsters. The test ground has a grid and posts so travel is visible. Holding the left mouse button, a ground touch, or the mobile Move stick pathfinds the local character, with local prediction and remote interpolation. Release stops the walk. Right click attacks the clicked entity, including the health bar and name plate above it, and holding right click over that entity repeats basic attack on the configured cooldown. The Game Server enforces the cooldown and the minimum swing interval. The dummy, other entities, and the local character show a health bar that drops with damage. Damage you deal appears above the enemy, and damage you take appears above your character. Nearby dummies chase and hit the player, and the HUD shows local HP. Killing the dummy shows a visible death, then unspawn, then respawn. Player names stay visible. The dummy name appears on hover, after a right-click target, or after a hit. Name plates use the smaller Mu-like cyan name on a translucent dark plate by default, and the player can change style and size. The camera always follows the character. F10 enables middle-drag rotate and wheel zoom.
