# Floating Combat Text

## Intent

Show Mu-like combat results above the target so hits are readable without watching the chat log.

## Rules

- When the local player damages an enemy, the damage amount appears above that enemy.
- When a monster damages the local player, the amount appears above the local character.
- Nearby fights between other players stay silent.
- Numbers follow the living target, rise while they fade, and hold full opacity for the first part of their life.
- Rapid multi-hits jitter so they do not stack on one pixel.
- The Game Server stays authoritative. The client only presents combat results it already receives.
- A missed player attack shows Miss above the monster. A missed swing still spends cooldown and deals no damage.

## Slice status

Implemented for dealt damage, taken damage, and PvM misses. Crit, Magic, Heal, DoT, and Immune styles exist for later combat outcomes.
