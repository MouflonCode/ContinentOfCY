# Inventory

## Intent

Keep a Mu-like inventory. Worn gear lives in equipment slots. Everything the character is carrying and not wearing lives in a storage grid.

## Window

- `I` or the bag button opens and closes the inventory window.
- The left pane shows equipment slots.
- The right pane shows storage.
- Clicks on the inventory window stay HUD input, so they do not move or retarget the character.
- While chat is focused, inventory hotkeys wait.
- Hovering a storage item shows a tooltip with the item name. Stacks also show the count. Unstacked gear shows the footprint. The tooltip hides while that item is being dragged.

## Storage grid

- Storage is an 8 by 8 grid, 64 slots.
- Each item occupies a rectangle of slots. The item stays in that footprint until the player moves it.
- A move succeeds only when the whole rectangle fits on the grid and every covered slot is empty, or already belongs to that same item.
- First-fit placement scans from the top-left, left to right, then top to bottom.

## Item footprints

| Item | Width | Height |
| --- | --- | --- |
| Placeholder Sword | 1 | 3 |
| Placeholder Bow | 2 | 3 |
| Placeholder Helmet | 2 | 2 |
| Placeholder Armor | 2 | 3 |
| Placeholder Gloves | 2 | 2 |
| Placeholder Boots | 2 | 2 |
| Placeholder Shield | 2 | 2 |
| Small Healing Potion | 1 | 1 |
| Small Mana Potion | 1 | 1 |
| Jewel of Bless | 1 | 1 |
| Arrows | 1 | 1 |

Later catalog items keep their own width and height on the same grid.

## Stacking

- Potions, jewels, and arrows stack.
- A stack holds at most 9999.
- Adding more of a stackable item fills existing stacks of that item first, then opens a new stack in the first free slot.
- A stack that would pass 9999 keeps 9999 and puts the remainder on a new stack.
- Dropping one stack onto another stack of the same item merges them. Any leftover stays on the dragged stack.
- Armor, weapons, and shields stay unstacked. Each piece is its own item with count 1.

## Slice status

The Unity inventory window uses its own UI Toolkit document, the same way the HUD and chat do. Layout lives in `GameInventory.uxml` and `GameInventory.uss`, so inventory style can change in UI Builder without editing `GameHud`. Storage draws the Shared 8 by 8 bag, including multi-slot footprints and stack counts. Hovering an item shows the inventory tooltip until a drag starts. While the player drags an item, it snaps onto the grid cells under the cursor. Free cells that fit the footprint highlight green, and blocked cells highlight red. Release drops the item onto those cells when they fit. A blocked drop returns the item to its previous cells. Dropping a stack onto the same stackable item merges them. Until Game Server inventory packets exist, the client seeds a starter bag so the grid can be used in the slice. Equip, unequip, loot, shops, and persistence stay later. The Game Server will own bag state and use the same Shared placement and stack rules.
