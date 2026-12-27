# Skills

## Intent

Give combat an extendable skill base. Later skills, attacks, animations, and VFX plug in through catalog rows and presentation keys, without rewriting click, lock, chase, or hit resolution.

## Rules

- The Shared skill catalog is the source of truth. Each skill has an id, name, kind, delivery, weapon requirement, range, damage, cooldown, repeat flag, projectile speed, line width, pierce count, animation key, and VFX key.
- Kind is melee, weapon-ranged, or magic. Delivery is melee hit, projectile, or line.
- Magic skills need no weapon. Weapon-ranged skills record a bow requirement for later equipment. This slice does not block dummy skills by stance.
- Left click uses standard attack. Unarmed or melee stance uses standard melee. Bow stance uses standard ranged.
- Right click uses the selected skill-bar skill.
- Digits 0-9 use the skill bound to that hotkey. Hover a skill icon and press Ctrl plus a digit to assign it. Assigning a digit already used by another skill moves the hotkey.
- One click locks the target. The Game Server walks the character into that skill's range with a clear shot, then repeats the skill on cooldown until the target dies, the target leaves view, the player moves, or the player locks a different enemy. The client predicts that same chase so ranged stops stay smooth. The client also drops the lock when the target dies or despawns, so a later respawn with the same entity id does not restart chase.
- Targeted skills, including melee, weapon-ranged, and magic projectile or line delivery, turn the caster toward the locked target and fire only while facing it. Later area skills can skip that facing rule.
- Melee delivery applies damage immediately when range, sight, and facing are clear. Projectile delivery launches a homing shot from a legal firing point. Damage lands when the shot arrives. If the target dies or despawns first, the shot fizzles. Each landed player skill then rolls hit chance and subtracts monster Defense. See [Controls and combat](controls-and-combat.md).
- Line delivery builds a segment from the caster toward the locked target out to skill range, shortens it at the first blocked cell, and damages living monsters whose bodies overlap the line, nearest first, until pierce count or the wall. Homing shots stay homing.
- Packets carry skill id. The client presentation tables own animation and VFX. The Game Server owns whether the skill hits.
- Adding a later skill means adding a catalog definition and mapping its animation and VFX keys. Input, lock, chase, and delivery dispatch stay the same.
- New deliveries later, such as self-buff or ground area skills, add a delivery handler. They do not change left click, right click, or lock cancel.

## Slice skills

- Standard melee: range 2.5, damage 12
- Standard ranged: range 14, damage 10, arrow
- Dummy Slash: melee skill, range 2.5, damage 18
- Dummy Shot: weapon-ranged skill, range 14, damage 16, arrow
- Dummy Bolt: magic skill, no weapon, range 14, damage 14, spell bolt
- Dummy Beam: magic line skill, no weapon, range 14, damage 15, width 0.8, pierce 3

The character starts with Dummy Slash, Dummy Shot, Dummy Bolt, and Dummy Beam on the skill bar. Dummy Slash is selected by default. Those four skills start bound to hotkeys 1-4.

## Presentation

- The client looks up the skill animation key and plays it on the character visual child. `CombatAnimHook` passes that key to `ICharacterAnimPlayer`. The placeholder player still pulses, with a small scale difference per key, and records the distinct AnimationKey.
- `CharacterAnimCatalogSO` maps each AnimationKey to a future clip or Animator state name. Missing clips fall back to the placeholder pulse. A later rigged character can swap in `AnimatorCharacterAnimPlayer` without changing SkillCatalog, CombatPresenter, sockets, or appearance data.
- The client looks up the skill VFX key. Melee flashes the target. Arrows and magic bolts fly as pooled placeholders over the projectile travel time. Line skills draw a placeholder beam along the same shortened segment.
- Later clips and prefabs replace those mappings. Pulse and later Animator playback stay on the visual child so name plates and health bars do not scale.

## Slice status

Implemented as the combat base with dummy skills, a skill bar, skill hotkeys, placeholder animation pulse on the character visual, placeholder projectile VFX, a dummy line beam, and turn-to-target facing for targeted melee, ranged attacks, and spells. Authored skill clips are still later work.
