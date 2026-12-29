# Inventory

## Intent

Keep a Mu-like inventory. Worn gear lives in equipment slots. Everything the character is carrying and not wearing lives in a storage grid.

## Window

- `I` or the bag button opens and closes the inventory window.
- The left pane shows equipment slots. Drag a storage item onto a legal slot to equip it. Drag worn gear back onto storage to unequip it.
- MainHand is the sword slot. OffHand is the shield slot. See [Equipment](equipment.md).
- The right pane shows storage.
- Clicks on the inventory window stay HUD input, so they do not move or retarget the character.
- While chat is focused, inventory hotkeys wait.
- Storage items and worn gear show the live 3D prefab when a named prefab exists. Placeholder armor, starter potions, and jewels use emblem icons. The inventory keeps one pooled model per visible instance, renders those models with one camera into one atlas, and UI Toolkit samples that atlas. The stage runs only while the inventory window is open, so later plus-level shine can play on the same live models.
- Hovering a storage item shows a tooltip with the item name. Stacks also show the count. Unstacked gear shows the footprint. Gear tooltips also show item level, scaled min/max attack or spell damage or defense, rolled options, and each option bonus. The tooltip hides while that item is being dragged.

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
| Long Axe | 2 | 3 |
| Quiver | 2 | 3 |
| Wooden Shield | 2 | 2 |
| Trainee Bow | 2 | 3 |
| Fist Claw | 1 | 2 |
| Great Hammer | 2 | 4 |
| Great Scythe | 2 | 4 |
| Trainee Spell Book | 1 | 2 |
| HP Potion | 1 | 1 |
| Iron Shield | 2 | 2 |
| Iron Sword | 2 | 3 |
| Holy Cross Staff | 1 | 4 |
| Trainee Wand | 1 | 2 |
| Silver Sword | 1 | 3 |

Later catalog items keep their own width and height on the same grid. Shared item keys match the client prefab names, such as `silver_sword`. Catalog rows live in `Shared/items.json` and load at startup on the Game Server and the Unity client.

## Stacking

- Potions, jewels, and arrows stack.
- A stack holds at most 9999.
- Arrows belong in a Quiver, and a Quiver holds up to 9999 Arrows. Until quiver storage is live, the starter bag may still place Arrow stacks on the storage grid.
- Adding more of a stackable item fills existing stacks of that item first, then opens a new stack in the first free slot.
- A stack that would pass 9999 keeps 9999 and puts the remainder on a new stack.
- Dropping one stack onto another stack of the same item merges them only when key, item level, and rolled options match. Any leftover stays on the dragged stack.
- Armor, weapons, and shields stay unstacked. Each piece is its own item with count 1.
- Catalog identity is the item key. Bag `InstanceId` stays a runtime instance number. Instances carry `itemLevel`, default 0, clamped 0-15. Catalog rows do not store plus level.
- Starter bag items stay item level 0 with no rolled options.

## Slice status

The Unity inventory window uses its own UI Toolkit document, the same way the HUD and chat do. Layout lives in `GameInventory.uxml` and `GameInventory.uss`, so inventory style can change in UI Builder without editing `GameHud`. Storage draws the Shared 8 by 8 bag, including multi-slot footprints and stack counts. Named items draw their live 3D prefab in the storage cell and on the matching equipment slot. Hovering an item shows the inventory tooltip until a drag starts. While the player drags an item, it snaps onto the grid cells under the cursor. Free cells that fit the footprint highlight green, and blocked cells highlight red. Release drops the item onto those cells when they fit. A blocked drop returns the item to its previous cells. Dropping a stack onto the same stackable item merges them when key, item level, and options match. Until Game Server inventory packets exist, the client seeds a starter bag so the grid can be used in the slice. The starter bag includes an Iron Sword, a Silver Sword, a Wooden Shield, a Trainee Bow, a Quiver, and Arrows so the hand rules can be tried. Drag equips and unequips through Shared `ItemEquipMove`. Loot, shops, inventory packets, and persistence stay later. The Game Server will own bag state and use the same Shared placement, stack, and equip rules.
