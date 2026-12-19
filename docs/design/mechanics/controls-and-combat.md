# Controls And Combat

## Intent

Keep Mu 97D-style controls.

## Rules

- Left click on the ground moves the character to that point.
- The local character starts moving as soon as the click is sent. Other visible entities interpolate between Game Server movement snapshots so travel stays smooth.
- The local character stays on the predicted path until the Game Server confirms arrival. Small late snapshots do not pull it backward.
- A short right click uses the currently selected skill on the target or toward the cursor.
- The camera always follows the local character when the character moves.
- F10 toggles camera rotation and zoom. The choice is remembered on the client.
- When that mode is on, hold the right mouse button and drag to rotate the camera around the character, and use the mouse wheel to zoom in and out.
- The vertical slice ships one selected skill: basic attack.
- The Game Server is authoritative for movement and damage.
- Enemies and other targets show a health bar above the body. The bar drops as the target takes damage and disappears when the target dies.
- Player and NPC names stay visible above the body. Monster names appear while the cursor is over the monster, while it is the current target, or for a few seconds after combat. Names hide when the entity dies.
- Name plates default to a modern card with a dark back and accent line. F8 or the HUD Style button cycles Modern, Minimal, and Classic. The HUD Size button cycles S, M, and L. The client remembers both choices.

## Slice status

Implemented with placeholder characters and one dummy monster. Left click moves on the ground, with local prediction and remote interpolation. A short right click attacks the clicked entity. The dummy and other non-local entities show a health bar that drops with damage and hides on death. Player names stay visible. The dummy name appears on hover, after a right-click target, or after a hit. Name plates use the modern card style by default, and the player can change style and size. The camera always follows the character. F10 enables right-drag rotate and wheel zoom.
