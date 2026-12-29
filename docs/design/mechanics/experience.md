# Experience

## Intent

Award Mu-like experience when a monster dies, raise character level from that experience, and keep the award path ready for later parties. Kill value grows with monster level. The experience needed for the next level grows faster, so hunting near your own level stays the useful path.

## How a kill pays

1. A monster dies. The last player who damaged it is the killer.
2. The Game Server builds the recipient list. Solo play uses the living killer. Later parties use living party members within 10 units of the monster.
3. The kill value uses the monster level and the recipient level. Solo play uses the killer's level. A party uses the average level of the in-range members.
4. The party pot is that kill value times the party bonus. Solo play uses 100%.
5. The pot splits by level. Solo play gives the whole pot to the killer.
6. Each recipient share is multiplied by that Game Server's live `expRate`.
7. Each recipient adds that share to current experience and levels up while the total covers the next level.

Experience comes from the monster's configured `level` in the Game Server spawn file. HP, Defense, and other combat stats do not change the kill value. See [Enemy spawns](enemy-spawns.md).

A nearby player who is not the killer, and is not in the killer's later party, gains no experience from that kill. Damage share among unpartied attackers stays later.

## Server rate

Each Game Server reads `expRate` from its config file. The default is 1. A rate of 10 awards 10 times the normal kill share, so leveling is 10 times faster. Lorencia-1 reads `config/game-1.json`. Lorencia-2 reads `config/game-2.json`. A missing or invalid rate, or a rate below 1, stays 1. Editing `expRate` applies on the next Game Server tick. Players stay connected, and later kills use the new rate.

The tables below are the 1x values. At `expRate` 10, a level 1 Dummy pays 80, and a new character reaches level 2 in 2 kills instead of 13. The level curve itself stays the same.

## Kill value

The base kill value depends only on monster level:

```
base = ((monster level + 25) * monster level) / 3
```

Integer division truncates toward zero. A monster level below 1 counts as 1.

| Monster level | Base EXP |
| --- | ---: |
| 1 | 8 |
| 2 | 18 |
| 5 | 50 |
| 10 | 116 |
| 20 | 300 |
| 50 | 1,250 |
| 100 | 4,166 |
| 200 | 15,000 |
| 400 | 56,666 |

Kill value grows a little faster than monster level. A level 10 monster is worth 14.5 times a level 1 Dummy. A level 100 monster is worth about 521 times a level 1 Dummy.

Lorencia-1 Dummies are level 1 and pay 8 EXP to a nearby-level killer. Lorencia-2 Dummies are level 2 and pay 18 EXP.

Fighting a monster above your level pays that monster's higher base value. There is no extra bonus beyond that base.

## Level penalty

A character may hunt a monster up to 10 levels below without a penalty. Past that gap, the kill value shrinks:

```
if character level > monster level + 10:
    EXP = base * (monster level + 10) / character level
EXP is at least 1
```

The gap uses the same level that fed the kill value: the killer's level when solo, or the party average when partied.

| Character level | Level 1 Dummy | Level 2 Dummy | Level 10 monster |
| --- | ---: | ---: | ---: |
| 1 | 8 | 18 | 116 |
| 11 | 8 | 18 | 116 |
| 12 | 7 | 18 | 116 |
| 15 | 5 | 16 | 116 |
| 20 | 4 | 12 | 116 |
| 21 | 4 | 11 | 110 |
| 30 | 2 | 8 | 77 |
| 50 | 1 | 4 | 46 |
| 100 | 1 | 2 | 23 |

A level 12 character still gets 18 EXP from a level 2 Dummy, because 12 is not more than 2 + 10. The same character gets 7 EXP from a level 1 Dummy. Farming far below your level collapses toward 1 EXP per kill.

## Level curve

Experience on the character is progress toward the next level, not a lifetime total. Level 1 starts at 0. The classic Mu table stores the total experience needed to reach a level:

```
if level <= 1:
    total = 0
else if level < 256:
    total = 10 * (level + 8) * (level - 1) * (level - 1)
else:
    total = 10 * (level + 8) * (level - 1) * (level - 1)
            + 1000 * (level - 247) * (level - 256) * (level - 256)
```

The experience needed to leave the current level is the next total minus the current total. The cap is level 400. At 400, further experience is discarded and the HUD shows EXP MAX.

| Level | EXP to next | Total EXP to reach this level | Level 1 Dummy kills | Same-level kills |
| --- | ---: | ---: | ---: | ---: |
| 1 | 100 | 0 | 13 | 13 |
| 2 | 340 | 100 | 43 | 19 |
| 5 | 1,420 | 2,080 | 178 | 29 |
| 10 | 4,420 | 14,580 | 553 | 39 |
| 20 | 14,920 | 101,080 | 3,730 | 50 |
| 50 | 82,420 | 1,392,580 | 82,420 | 66 |
| 100 | 314,920 | 10,585,080 | 314,920 | 76 |
| 200 | 1,229,920 | 82,370,080 | 1,229,920 | 82 |
| 255 | 1,988,920 | 169,677,080 | 1,988,920 | 84 |
| 256 | 2,014,400 | 171,666,000 | 2,014,400 | 85 |
| 300 | 9,486,920 | 377,963,080 | 9,486,920 | 292 |
| 399 | 69,195,800 | 3,752,952,280 | 69,195,800 | 1,228 |

The Dummy-kill column uses the level penalty, so a high-level character needs far more than `need / 8` kills. The same-level column is the useful hunt: kill value and the next-level cost both rise, and kills per level climb slowly from 13 at level 1 to 85 at level 256. After 256 the extra cubic term makes each level much more expensive.

Early slice levels, hunting the current Dummies:

| Level | EXP to next | Level 1 Dummy EXP | Level 1 kills | Level 2 Dummy EXP | Level 2 kills |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 100 | 8 | 13 | 18 | 6 |
| 2 | 340 | 8 | 43 | 18 | 19 |
| 5 | 1,420 | 8 | 178 | 18 | 79 |
| 10 | 4,420 | 8 | 553 | 18 | 246 |
| 11 | 5,200 | 8 | 650 | 18 | 289 |
| 12 | 6,040 | 7 | 863 | 18 | 336 |
| 15 | 8,920 | 5 | 1,784 | 14 | 638 |

A new character on Lorencia-1 needs 13 Dummy kills to reach level 2. The same character on Lorencia-2 needs 6 level 2 Dummy kills. By level 10, staying on level 1 Dummies takes 553 kills for the next level, while same-level hunting takes 39.

## Level up

- Extra experience carries into the next level. One kill can raise more than one level.
- A level up restores the character to full HP.
- A later level up also grows the four base stats and awards 1 Talent Point. Levels 1 through 9 bank those points. At level 10, further experience waits until Class Awakening is confirmed. Slice characters still skip stat growth, Talent Points, and the class lock, and they can currently level past 10. See [Stats and talents](stats-and-talents.md) and [Classes](classes.md).
- Level and experience persist on the character with last position when the session leaves.
- The local HUD shows level in the badge under the unit-frame portrait, and experience toward the next level on the bottom bar between the health and mana orbs. The orb value plaques sit on that same line. The chat log notes each gain and a level up.
- Experience packets go only to the player who gained the experience.

## Party share

Parties are not live yet. Kill awards already use the Mu party path so a later party book can plug in without rewriting the formula.

- When the killer is in a party, only living party members within 10 units of the monster share the kill.
- Party size for the bonus is the number of members who are in range, not the full party list.
- The kill value uses the average level of those in-range members, then the same level penalty.
- The party pot is the kill value times the classic party bonus.
- The pot splits by level. A higher-level member takes a larger share. A share is at least 1.

| In-range members | Party bonus | Pot from a 100 EXP kill | Equal-level share |
| --- | ---: | ---: | ---: |
| 1 | 100% | 100 | 100 |
| 2 | 160% | 160 | 80 |
| 3 | 180% | 180 | 60 |
| 4 | 200% | 200 | 50 |
| 5 | 220% | 220 | 44 |

A bigger party raises the pot, then splits it. Each equal-level member earns less per kill than a solo hunter, and the party earns more total experience from that kill. Two level 10 characters sharing a 10 EXP kill make a pot of 16, and each takes 8.

If one in-range member is level 20 and the other is level 10, the pot still splits 20:10. From a 30 EXP pot, the level 20 member takes 20 and the level 10 member takes 10.

A party member farther than 10 units from the monster is left out of the bonus count, the average level, and the split.

## Slice status

Implemented for solo monster kills on the test map. A level 1 Dummy awards 8 experience to a nearby-level killer at `expRate` 1. Each Game Server can raise that rate in its config file and reload it while players stay connected. The HUD shows level and experience. Parties, damage-share among unpartied attackers, zen, and item drops stay later. Formulas live in Shared `MonsterExp`, `LevelCurve`, `PartyExpShare`, and `ExpRate`.
