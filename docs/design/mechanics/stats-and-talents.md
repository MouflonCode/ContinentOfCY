# Stats And Talents

## Intent

Base stats rise with level. Talent Points and equipment create the build. Class coefficients decide how those same stats become combat power. See [Classes](classes.md), [Talent trees](talent-trees.md), [Skills](skills.md), and [Equipment](equipment.md).

## Base stats

- Strength
- Agility
- Stamina
- Energy

These rise uniformly with level. Every class at the same level has the same four base stats. Players do not spend level-up points on stats. Level comes from kill experience. See [Experience](experience.md).

| Attribute | Primary contribution | Design note |
| --- | --- | --- |
| Strength | Physical Attack | Important to Knight, Ranger, and physical Mage Blade builds |
| Agility | Attack speed, Attack Success Rate, and evasion | Kept from dominating every offensive and defensive calculation |
| Stamina | Maximum HP and physical survivability | Knight receives stronger class HP scaling. Every class still uses Stamina |
| Energy | Maximum MP and Magic Attack | Wizard receives the strongest magical scaling. Mage Blade uses a lower hybrid coefficient |

A Class Reset keeps the four base stats that belong to the character's current level. The new class reads those same numbers through its own coefficients, gear, skills, and talents. See [Classes](classes.md).

## Derived combat values

The Game Server owns these values. The client may display them.

| Value | Sources |
| --- | --- |
| Physical Attack | Strength, weapon, talents, equipment |
| Magic Attack | Energy, optional staff, book, or scepter, talents, equipment |
| Max HP | Level, Stamina, class coefficient, talents, equipment |
| Max MP | Level, Energy, class coefficient, talents, equipment |
| Attack Success Rate | Level, Agility, talents |
| Attack interval | Weapon, Agility, talents, equipment, clamped by `minAttackCooldownMs` |
| Defense | Stamina, armor, talents, equipment |

Magic can be cast unarmed. A matching staff, book, or scepter raises Magic Attack. Weapon Mastery unlocks higher magic-weapon tiers.

Exact percentages stay later, after monster Defense Rate, Magic Defense, player Defense, weapon damage ranges, attack intervals, and monster HP curves exist. Until those formulas land, the slice keeps Attack Success Rate 60, HP 100, and Dummy damage.

Critical hits stay later. First combat uses hit chance, Defense subtraction, cooldown, and MP.

## Combat rates

- Physical skills roll Attack Success Rate against a monster's Defense Rate.
- Spells roll Attack Success Rate against a monster's Magic Defense.
- This slice uses a placeholder Attack Success Rate of 60 for every player.
- A successful hit subtracts the monster's Defense from skill damage, with a minimum of 1. Defense Rate and Magic Defense control evasion.
- See [Controls and combat](controls-and-combat.md).

Later player Magic Defense can raise that spell evade rating. Defense remains the damage subtraction on a successful hit.

## Talent Points

- Each level from 1 to 400 awards 1 Talent Point.
- Levels 1 through 9 bank those points. They cannot be spent before Class Awakening.
- At level 10, after Class Awakening, the character has 10 spendable points.
- A level 400 character has earned 400 Talent Points in total.
- Points are spent in the chosen class tree only.
- A 400-point budget cannot buy every talent. Builds specialize.
- A Talent Reset refunds spent points inside the same class.
- A Class Reset returns spent Talent Points so the player can spend them in the new class tree.

## Talent tree shape

Each class has four branches:

| Branch | Purpose | Typical contents |
| --- | --- | --- |
| Weapon Mastery | Unlock and improve weapon families and proficiency tiers | Weapon access, weapon damage, accuracy, attack speed |
| Combat Abilities | Unlock active attacks and improve them | Single-target skills, area skills, short Defense reduction, buffs |
| Defensive Mastery | Improve survival and defensive equipment | HP, armor, shield, Defense, Magic Defense as evade |
| Class Specialization | Create different builds inside the same class | Sustained damage, mana efficiency, hybrid effects, monster-focused bonuses |

Talent kinds:

- Unlock: grants a skill, weapon family, armor tier, or passive.
- Ranked passive: several ranks of an incremental bonus.
- Active skill: placed on the Mu skill bar and used with right click or a hotkey.
- Buff: timed effect with duration and cooldown, placed on the same bar.
- Keystone: high-cost defining talent with earlier investment and a level gate.

Passives stay always on after purchase and need no bar slot.

## Rank costs and gates

These costs and gates are placeholders for later tuning. A tier cost is per rank.

| Tier | Level gate | Cost per rank | Purpose |
| --- | ---: | ---: | --- |
| I Basic | 10 | 1 TP | Core proficiency and starter passives |
| II Advanced | 50 | 2 TP | Build direction and improved skills |
| III Expert | 100 | 3 TP | Strong passives and advanced abilities |
| IV Master | 200 | 5 TP | Major specialization and powerful buffs |
| V Ultimate | 300 | 8 TP | Defining keystone talents |

Talent ranks have explicit caps. Level gates and prerequisites prevent early access to powerful talents.

## Prerequisites

- A talent may require a minimum rank in one or more earlier talents.
- A branch keystone requires meaningful investment in that branch.
- A weapon unlock requires its mastery talent.
- A skill upgrade requires the base skill to be unlocked.
- A player is not forced to invest in a weapon family they will not use, unless that family is a deliberate class-wide gate.

## Slice status

Kill experience and leveling are live. Base stats, Talent Point awards, and talent spend are still documented only. Players currently use a placeholder Attack Success Rate of 60 so PvM hits can roll against monster Defense Rate and Magic Defense. A level up restores HP. Stats still stay at the slice values. Full class trees live in [Talent trees](talent-trees.md).
