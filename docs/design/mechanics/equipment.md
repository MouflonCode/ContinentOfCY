# Equipment

## Slots and types

- Armor: helmet, armor, gloves, boots
- Weapons: swords, daggers, axes, maces, spears and scythes, scepters, books, staffs, bows and crossbows
- Shields
- Items may be one-handed or two-handed

## Power

- Equipment can buff base stats.
- Class gear requires the matching locked class. After a Class Reset, the player switches to the new class set. See [Classes](classes.md).
- Later attack-speed bonuses can shorten skill cooldowns, but swings still wait for the configured minimum cooldown.
- Buffs increase with item level.
- All items can reach +15.
- Each plus level increases buffs by a set percent and changes item shine.
- An item can have at most 7 options.
- Required character level rises with plus level. Example intent: a sword at +9 may need level 100, +11 may need 120, +15 may need 380.

## Slice status

Presentation slots now exist on the client: Head, Armor, Gloves, Boots, MainHand, and OffHand. Shields use OffHand. `EquipmentLoadout` stores visual item ids and combined `VisualMaskFlags`. `CharacterSocketRig` attaches placeholder visuals and can hide hair when Head sets HideHair. The placeholder helmet sits on the skull. A two-handed MainHand item blocks the OffHand visual. The HUD Unarmed / Melee / Bow toggle writes placeholder MainHand ids into that same loadout. The HUD unit frame shows a live 3D head preview of the local character and updates when appearance or loadout changes. Later equipped weapons replace the toggle by writing real item ids. `WorldView.ApplyLoadout` is the entry point for later Game Server equipment state. Bags, item stats, plus levels, class locks, and equip packets are still later work. Magic skills still need no weapon.

