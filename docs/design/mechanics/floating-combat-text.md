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
- Miss text is supported by the client. Combat still always hits, so Miss does not appear until accuracy, agility, or item options can cause a miss.

## Slice status

Implemented for dealt and taken damage. Crit, Magic, Heal, DoT, Immune, and Miss styles exist for later combat outcomes.
