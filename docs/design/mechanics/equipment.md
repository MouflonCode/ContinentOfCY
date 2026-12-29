# Equipment

## Slots and types

- Armor: helmet, armor, gloves, boots
- Weapons: swords, daggers, axes, maces, spears and scythes, scepters, books, staffs, bows and crossbows
- Shields
- Items may be one-handed or two-handed

Daggers, spears and scythes stay in the item catalog. Their class assignment stays later. The first class families below are the locked set.

## Class families

Class defines the broad equipment families. Weapon and armor talents unlock proficiency tiers or improve performance with selected equipment. See [Classes](classes.md) and [Talent trees](talent-trees.md).

| Class | Main weapon families | Armor and off-hand |
| --- | --- | --- |
| Initiate | Starter unarmed, then the active trial class starter gear | Peasant look, then trial class starter armor |
| Knight | Swords, axes, maces | Heavy armor; shields |
| Wizard | Staffs, books | Caster armor and robes |
| Ranger | Bows, crossbows | Light armor |
| Mage Blade | Swords, axes, scepters | Knight-compatible armor families at reduced class HP and Defense coefficients |

Mage Blade does not inherit every Knight shield bonus unless a later balance pass grants a defined subset.

A trial class may wear that class's starter gear. Class Awakening, trial switch, Talent Reset, and Class Reset unequip illegal items into inventory. Items are never deleted.

## Magic weapons

Magic skills can be cast unarmed. A matching staff, book, or scepter raises Magic Attack. Weapon Mastery unlocks higher magic-weapon tiers.

- Wizard: staffs and books
- Mage Blade: scepters

## Proficiency tiers

| Proficiency tier | Illustrative requirement | Unlock effect |
| --- | --- | --- |
| Basic | Class access | Starter equipment |
| Advanced | 5 ranks in the relevant mastery | Advanced equipment tier |
| Expert | 15 cumulative mastery investment | Expert equipment tier |
| Master | 30 cumulative mastery investment | Master equipment tier |

These figures are placeholders. Requirements follow equipment tier and expected character level. A player can specialize in one weapon family.

## Power

- Equipment can buff base stats.
- Class gear requires the matching locked class, or the matching trial class below level 10. After a Class Reset, the player switches to the new class set. See [Classes](classes.md).
- Higher tiers also require the matching mastery talent.
- Later attack-speed bonuses can shorten skill cooldowns, but swings still wait for the configured minimum cooldown.
- Buffs increase with item level.
- All items can reach +15.
- Each plus level increases buffs by a set percent and changes item shine.
- An item can have at most 7 options.
- Required character level rises with plus level. Example intent: a sword at +9 may need level 100, +11 may need 120, +15 may need 380.

## Slice status

Presentation slots now exist on the client: Head, Armor, Gloves, Boots, MainHand, and OffHand. Shields use OffHand. `EquipmentLoadout` stores visual item ids and combined `VisualMaskFlags`. `CharacterSocketRig` attaches placeholder visuals and can hide hair when Head sets HideHair. The placeholder helmet sits on the skull. A two-handed MainHand item blocks the OffHand visual. The HUD Unarmed / Melee / Bow toggle writes placeholder MainHand ids into that same loadout. The HUD unit frame shows a live 3D head preview of the local character and updates when appearance or loadout changes. Later equipped weapons replace the toggle by writing real item ids. `WorldView.ApplyLoadout` is the entry point for later Game Server equipment state. Unequipped gear lives in the inventory storage grid. See [Inventory](inventory.md). Item stats, plus levels, class locks, mastery gates, and equip packets are still later work. Magic skills can still fire with no weapon.
