# Classes, Trials, And Level 10 Lock

## Intent

Players start as one customizable Initiate, try each class through town trainers, then lock one class at level 10. After the early game, power comes from that class tree and equipment more than raw stats. See [Stats and talents](stats-and-talents.md), [Talent trees](talent-trees.md), [Skills](skills.md), and [Equipment](equipment.md).

## Classes

- Initiate
- Knight
- Wizard
- Ranger
- Mage Blade (hybrid)

Initiate is the pre-lock state. Knight, Wizard, Ranger, and Mage Blade are the four playable classes.

## Class identity

| Class | Role | Strengths | Trade-offs |
| --- | --- | --- | --- |
| Initiate | Pre-class starter | Tries any class before level 10 | No talent spend; Peasant look and starter combat |
| Knight | Melee physical specialist | Strong HP, Defense, shields, sustained melee | Limited ranged pressure and magical specialization |
| Wizard | Dedicated magic specialist | High Magic Attack, area spells, mana utility | Lower physical durability; depends on MP |
| Ranger | Ranged physical specialist | Range, attack speed, critical builds | Weaker when pressured in melee; lower durability than Knight |
| Mage Blade | Hybrid melee and magic | Swords, axes, Knight-family armor, and spells | Lower HP and Defense than Knight; lower peak damage than dedicated Knight or Wizard |

Class coefficients change derived combat values. The four base stats stay the uniform stats for that level. See [Stats and talents](stats-and-talents.md).

Mage Blade may wear the defined Knight-compatible sword, axe, and armor families. It does not inherit Knight HP and Defense coefficients. Mage Blade magical damage stays below a similarly invested Wizard. Mage Blade physical damage stays below a similarly invested Knight on specialist weapon paths. Hybrid damage gives flexibility against different defenses.

## Initiate and town trials

- New characters start as Initiate at level 1.
- Until level 10, the player may speak to a class trainer in town and take that class as a free trial.
- Trial classes are Knight, Wizard, Ranger, and Mage Blade.
- Switching trial class is free below level 10.
- A switch requires the character to stand inside town bounds, out of combat, untargeted by an enemy, and alive.
- Trial switching keeps level, experience, the four base stats, and banked Talent Points.
- Talent Points cannot be spent before Class Awakening.
- The active trial class grants that class's starter weapon, armor options, basic attack, and two trial skills.
- Illegal class gear unequips into inventory on a switch. Items are never deleted.
- Trial cooldowns for the previous class clear on a switch.
- Town combat stays on for the current slice. Trainers still require town bounds and an out-of-combat state. See [Safe zone](safe-zone.md).

### Trial skills

| Class | Trial skills | What the player learns |
| --- | --- | --- |
| Knight | Power Strike; Guard | Single-target melee, shield and armor value, survivability |
| Wizard | Fire Bolt; Focus | Ranged spell targeting and mana use |
| Ranger | Power Shot; Rapid Shot | Ranged physical attacks, attack speed, range |
| Mage Blade | Arcane Strike; Flame Bolt | Mixing a melee weapon with a magical attack |

These trial skills are temporary. After Class Awakening, the permanent Combat Ability talents unlock the class skill list. See [Skills](skills.md).

An Initiate with no trial class uses unarmed standard attack. Until trainers exist, the vertical slice still grants the Dummy skill bar.

## Class Awakening

- At level 10 the player must confirm one permanent class.
- The active trial class may be preselected. Confirmation is still required.
- Further experience waits at level 10 until Class Awakening is confirmed. The character may keep playing at level 10.
- After confirmation, class gear, skills, and talents stay on that class tree. Classes do not mix. A Knight cannot buy Wizard talents.
- Talent Points become spendable. A newly awakened level 10 character has 10 points.
- After confirmation, a class change uses Class Reset.

## Talent Reset

Talent Reset refunds spent points inside the same class.

- The character stays the same class.
- The reset happens in town, out of combat, and alive.
- The cost is a cheaper trainer or NPC fee than Class Reset. Exact numbers stay later.
- Spent Talent Points return to the unspent pool.
- Skills and gear that required refunded talents leave the skill bar or unequip into inventory.

## Class Reset

Class Reset is a complete class change. It is not a routine talent respec.

- A dedicated NPC performs the reset.
- The gate is a meaningful currency or special-item cost plus a cooldown. Exact values and item sources stay later. A player cannot reset constantly.
- The character must stand in town, out of combat, untargeted, alive, and outside trade or other protected states.
- A confirmation screen lists what changes and what stays, including equipment that the new class cannot wear.
- The Game Server changes class, refunds Talent Points, and unequips illegal items as one transaction. A partial reset never leaves the character in an invalid state.
- The Game Server logs the old class, new class, cost, and source.

After a Class Reset:

| Character data | Result |
| --- | --- |
| Level and experience | Kept |
| Strength, Agility, Stamina, Energy | Kept exactly for the current level |
| Class | Changes to the newly selected class |
| Spent class Talent Points | Refunded in full |
| Unspent Talent Points | Kept |
| New class tree | Unlocked; refunded and unspent points are available |
| Old class skills | Disabled |
| Equipment | Illegal items move to inventory; new class restrictions apply |
| Quests and currency | Kept unless a specific reset quest says otherwise |

See [Stats and talents](stats-and-talents.md) and [Equipment](equipment.md).

## Authority

The Game Server validates trial switches, Class Awakening, Talent Reset, and Class Reset. The client displays the choices and the confirmation. Headless clients will use the same Shared class rules.

Later character persistence adds class, trial class, Talent Points, and talent ranks beside the current level and experience.

## Slice status

Documented only. Slice characters still enter as Initiate, keep the Dummy skill bar, and can currently level past 10. Town trainers, Class Awakening, Talent Reset, and Class Reset stay later. See [Experience](experience.md).
