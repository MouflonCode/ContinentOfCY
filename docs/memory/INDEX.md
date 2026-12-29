# Continent Of CY Memory Index

Read this file before changing the project.

## Knowledge base

- [ARCHITECTURE.md](ARCHITECTURE.md): runtime layout, processes, and networking
- [DECISIONS.md](DECISIONS.md): locked technical and design decisions
- [CHANGELOG.md](CHANGELOG.md): what changed, where, and why
- [SYSTEMS.md](SYSTEMS.md): current implemented systems and file map
- [../reports/stress-bot-join-reset.md](../reports/stress-bot-join-reset.md): open packed-bot join reset on the Windows Docker published-port path
- [../reports/packed-crowd-stress-in-network.md](../reports/packed-crowd-stress-in-network.md): 1 GB packed-town ramp with bots on the Docker network, confirmed 502
- [../reports/packed-field-stress-in-network.md](../reports/packed-field-stress-in-network.md): 1 GB packed-field ramp around `(50, 50)`, confirmed 128
- Watch hold: `run-stress-watch.bat` keeps in-network bots online so a local Unity client can log in and look at the crowd. A new start takes over a leftover hold instead of restoring the normal stack

## Design bible

- [../design/BIG_PICTURE.md](../design/BIG_PICTURE.md)
- [../design/mechanics/](../design/mechanics/)
- [../design/mechanics/classes.md](../design/mechanics/classes.md): Initiate, town trials, Class Awakening, Talent Reset, Class Reset
- [../design/mechanics/stats-and-talents.md](../design/mechanics/stats-and-talents.md): base stats, Talent Points, rank gates
- [../design/mechanics/talent-trees.md](../design/mechanics/talent-trees.md): Knight, Wizard, Ranger, and Mage Blade trees
- [../design/mechanics/skills.md](../design/mechanics/skills.md): Mu skill bar, class skills, Dummy slice skills
- [../design/mechanics/equipment.md](../design/mechanics/equipment.md): class families, named starter items, item level, option pools, optional magic weapons, mastery tiers
- [../design/mechanics/inventory.md](../design/mechanics/inventory.md): 8 by 8 storage grid, item footprints, stacking, and instance item level

## Current milestone

Playable vertical slice: login, Game Server select from live registrations, character create with gender, 7 skin depths with undertones, expanded eye colors, hair color, Peasant outfits on Universal Base Characters heads, and gender hair styles, with Buns female only and Beard male only, and a sharp live appearance preview in an idle stance that opens on the upper body and can be rotated, panned within the upper body, and zoomed in on the face, whose skin recolor matches the selected swatch on the head, neck, and exposed outfit skin, and stays readable from every preview angle, and whose eye color paints only the irises, enlarged test map with placeholder walls and a marked town region around the origin, hold-to-move and click-to-move with pathfinding, world idle, walk, and run playback, town walk, and field walk that becomes a run after a few continuous steps, left-click standard attack, right-click selected skill, number-key skill use after Ctrl-assigning a hovered skill icon, a dark-fantasy chat window on its own UI Toolkit document above the health orb that does not steal movement or combat input, chat typing that blocks gameplay hotkeys, Enter-to-edit and Enter-to-send-then-leave, nearby Say, whisper, post, Say, Whisper, Post, and System log filters, and a scrollable Guild Wars-like two-tone chat log, chase-to-range with line of sight, melee, projectile, and line delivery, PvM hit chance against monster Defense Rate or Magic Defense, Defense subtraction on a hit, turn-to-target facing for targeted melee, ranged attacks, and spells, skill bar, target health bars, floating damage numbers, name plates, visible dummy death and respawn, player death with a nearby death animation and a full-health return to a random walkable point in the town safe area, per-server enemy spawn config, idle enemy roaming with pathfinding, monster aggro chase and leash, Area of Interest visibility, follow camera, nearby Say, whisper, post, and System chat, headless bots. Player presentation now uses an entity root plus appearance, loadout, and animation seams for later equipment, mounts, and skill clips. The inventory window lives on its own UI Toolkit document, shows worn gear and an 8 by 8 storage grid where each item keeps its Mu-like footprint, hovering a storage item shows a tooltip unless that item is being dragged, potions, jewels, and arrows stack to 9999, the starter bag holds an Iron Sword, a Silver Sword, a Wooden Shield, a Trainee Bow, a Quiver, and Arrows, named items show their live 3D model in storage and on equipment slots, and dragging gear onto the sword or shield slot equips it. Closing the client leaves the world, and one account has one live character on a Game Server. Combat stays on in the placeholder town. The 64-player visibility cap counts town bodies only. Town players use enter 22 / leave 26. Field players and monsters keep enter 40 / leave 46. Field players stay uncapped. When town slots are full, a closer hidden town player replaces the farthest known one. Town movers beyond 8 units replicate at 10 Hz. Field movers keep the 16-unit full-rate rule. Monster kills award Mu-like experience, the HUD shows level and experience, health and mana orbs drain as circular vials, each Game Server can set `expRate` in a live config file, spawn and rate edits apply while players stay connected, and the award path is ready for later party sharing.
