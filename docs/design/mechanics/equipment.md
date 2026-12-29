# Equipment

## Slots and types

- Armor: helmet, armor, gloves, boots
- Weapons: swords, daggers, axes, maces, spears and scythes, scepters, books, staffs, bows and crossbows
- Shields
- Items may be one-handed or two-handed

MainHand is the sword slot. OffHand is the shield slot.

- One-handed weapons, two-handed weapons, and bows equip in the sword slot.
- Shields equip only in the shield slot.
- A one-handed sword may also equip in the shield slot, so a character can dual wield.
- A Quiver equips only in the shield slot, and only while a one-handed bow is in the sword slot.
- A bow equips only in the sword slot. While that bow is equipped, the shield slot may hold only a Quiver.
- A two-handed item in the sword slot occupies both hands. Equipping one returns any shield-slot item to storage when that item fits.

Daggers and spears stay in the item catalog. Their class assignment stays later. The first class families below are the locked set.

## Named starter items

Shared item keys match the client prefab names under `Client/Assets/items/prefabs/`. The Game Server and the client look up the same key. Display names stay player-facing.

| Key | Name | Hands | Classes |
| --- | --- | --- | --- |
| `basic_arrow` | Arrow | Stored in a quiver | Ranger |
| `long_axe` | Long Axe | Two-handed | Knight, Mage Blade |
| `quiver` | Quiver | One-handed off-hand | Ranger |
| `wooden_shield` | Wooden Shield | One-handed | All classes |
| `trainee_bow` | Trainee Bow | One-handed | Ranger |
| `fist_claw` | Fist Claw | One-handed | All classes |
| `great_hammer` | Great Hammer | Two-handed | Knight, Mage Blade |
| `great_scythe` | Great Scythe | Two-handed | Knight, Mage Blade |
| `trainee_spellbook` | Trainee Spell Book | One-handed | Wizard, Mage Blade |
| `hp_potion` | HP Potion | Consumable | All classes |
| `iron_shield` | Iron Shield | One-handed | Knight, Mage Blade |
| `iron_sword` | Iron Sword | Two-handed | Knight, Mage Blade |
| `holy_cross_staff` | Holy Cross Staff | Two-handed | Wizard, Mage Blade |
| `trainee_wand` | Trainee Wand | One-handed | Wizard, Mage Blade |
| `silver_sword` | Silver Sword | One-handed | Knight, Mage Blade |

A Trainee Bow is one-handed. The other hand may hold only a Quiver. A Quiver equips only while a one-handed bow is equipped, and it holds up to 9999 Arrows. Arrows stack, and they belong in a Quiver. Quiver arrow storage is still later work. Until then the starter bag still holds Arrows on the storage grid, along with the Iron Sword, Silver Sword, Wooden Shield, Trainee Bow, and Quiver.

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
- Each plus level increases buffs by a set percent and changes item shine. The current placeholder scale is 5 percent per plus. +0 uses the catalog base. Option values stay separate from that scale.
- An item can have at most 7 options. A drop may roll at most 4 options.
- Catalog rows live in `Shared/items.json`. Option pools live in `Shared/item_option_pools.json`. Pool lookup uses weapon type for weapons and item kind for armor, shields, and other gear.
- Physical weapons roll `physicalAttack`. Staff, wand, and spellbook roll `magicAttack`. Armor and shield pools roll defense and max HP and omit skill.
- Sword drops may grant skill tag `slash`. Axe may grant `hack`. Staff may grant `power_wave`. The current placeholder skill chance is 50 percent. Hammer, scythe, bow, claw, wand, and spellbook omit skill until named.
- Catalog base attack, spell damage, and defense are placeholders and stay non-zero on gear so +1 through +15 can raise them. Option values are placeholders.
- Live monster loot waits for later work.
- Required character level rises with plus level. Example intent: a sword at +9 may need level 100, +11 may need 120, +15 may need 380.

## Slice status

Presentation slots now exist on the client: Head, Armor, Gloves, Boots, MainHand, and OffHand. MainHand is the sword slot. OffHand is the shield slot. Shields and the Quiver use OffHand. `EquipmentWear` holds the worn bag instances. `EquipmentLoadout` stores item keys and combined `VisualMaskFlags`. `CharacterSocketRig` attaches placeholder visuals or the named item prefabs and can hide hair when Head sets HideHair. The placeholder helmet sits on the skull. A two-handed MainHand item blocks the OffHand visual. Dragging a storage item onto a legal equipment slot equips it. Dragging worn gear back onto storage unequips it. The equipped MainHand item chooses Unarmed, Melee, or Bow stance. The HUD unit frame shows a live 3D head preview of the local character and updates when appearance or loadout changes. `WorldView.ApplyLoadout` is the entry point for later Game Server equipment state. Unequipped gear lives in the inventory storage grid. See [Inventory](inventory.md). Shared catalog load, item-level scaling, option pools, option bonus summing, and local equip rules are in place. Until inventory packets exist, the client applies those Shared rules. Live combat application of item stats, class locks, mastery gates, and equip packets stay later. Magic skills can still fire with no weapon. Named item art lives under `Client/Assets/items/`. Inventory storage cells and equipment slots draw the live 3D prefab. Each plus level changes item shine, and that shine can play on the same inventory models.
