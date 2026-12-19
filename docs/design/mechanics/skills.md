# Skills

## Intent

Give combat an extendable skill base. Later skills, attacks, animations, and VFX plug in through catalog rows and presentation keys, without rewriting click, lock, chase, or hit resolution.

## Rules

- The Shared skill catalog is the source of truth. Each skill has an id, name, kind, delivery, weapon requirement, range, damage, cooldown, repeat flag, projectile speed, animation key, and VFX key.
- Kind is melee, weapon-ranged, or magic. Delivery is melee hit or projectile.
- Magic skills need no weapon. Weapon-ranged skills record a bow requirement for later equipment. This slice does not block dummy skills by stance.
- Left click uses standard attack. Unarmed or melee stance uses standard melee. Bow stance uses standard ranged.
- Right click uses the selected skill-bar skill.
- One click locks the target. The Game Server walks the character into that skill's range, then repeats the skill on cooldown until the target dies, the player moves, or the player locks a different enemy.
- Melee delivery applies damage immediately. Projectile delivery launches a homing shot. Damage lands when the shot arrives. If the target dies or despawns first, the shot fizzles.
- Packets carry skill id. The client presentation tables own animation and VFX. The Game Server owns whether the skill hits.
- Adding a later skill means adding a catalog definition and mapping its animation and VFX keys. Input, lock, chase, and delivery dispatch stay the same.
- New deliveries later, such as self-buff or ground area skills, add a delivery handler. They do not change left click, right click, or lock cancel.

## Slice skills

- Standard melee: range 2.5, damage 12
- Standard ranged: range 14, damage 10, arrow
- Dummy Slash: melee skill, range 2.5, damage 18
- Dummy Shot: weapon-ranged skill, range 14, damage 16, arrow
- Dummy Bolt: magic skill, no weapon, range 14, damage 14, spell bolt

The character starts with Dummy Slash, Dummy Shot, and Dummy Bolt on the skill bar. Dummy Slash is selected by default.

## Presentation

- The client looks up the skill animation key. This slice plays a short placeholder pulse.
- The client looks up the skill VFX key. Melee flashes the target. Arrows and magic bolts fly as pooled placeholders over the projectile travel time.
- Later clips and prefabs replace those mappings.

## Slice status

Implemented as the combat base with dummy skills, a skill bar, placeholder animation pulse, and placeholder projectile VFX.
