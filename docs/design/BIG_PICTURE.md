# Continent Of CY Big Picture

Continent Of CY is a Mu Online 97D-inspired MMORPG. Players hold the ground or click a destination to move, left-click an enemy for standard attack, right-click to use the selected skill, and press a bound number key to use that skill. The client is Unity 3D. The backend is a custom C# server. Worlds are **Game Servers**, the same role Mu servers play.

## Principles

- Controls stay Mu-like: hold to move, click a destination to keep walking there, left-click an enemy for standard attack, right-click to use the selected skill, hover a skill icon and press Ctrl plus a digit to bind a hotkey, press that digit to use the bound skill, and the camera always follows the character. After enter world the character idles while standing, walks in the town safe zone, and outside town walks first then runs after a few continuous steps. Hold the left mouse button, a ground touch, or the mobile Move stick to pathfind toward the current destination. A left click and release, or a ground tap, keeps walking to that coordinate with pathfinding around walls. Releasing the Move stick stops the character. One click locks a living enemy, including its health bar and name plate. The character walks into range and repeats the attack on cooldown until the target dies, the target leaves view, or the player moves. A later respawn of that monster does not resume the lock. A locked attack also needs a clear shot. If a placeholder wall blocks the target, the character walks to a standable firing point, then attacks. Unarmed or melee stance uses a melee standard attack. Bow stance fires arrows. Magic skills need no weapon. Dummy Beam is a straight-line skill that stops on walls and damages monsters along the path. A targeted melee, ranged attack, or spell turns the character toward the target and fires only while facing it, so a sword, arrow, or bolt cannot leave from the back or side. F10 toggles middle-drag rotate and wheel zoom. Each session starts with camera rotate off so right click stays on targeting and skills. Movement is shown smoothly: the local character predicts the held path and chase-to-range, and other entities interpolate between Game Server snapshots. Enemies and other targets show a health bar that drops with damage and disappears on death. The local HUD health and mana orbs drain as circular vials, with the liquid level falling inside the well. Damage you deal appears above the enemy, and damage you take appears above your character. A killed dummy stays visible as a corpse, then unspawns, then respawns at its spawn point. That same spawn, death, unspawn, and respawn lifecycle is the base for later enemies. A player who reaches 0 HP dies in place, nearby clients see the death animation, and after the linger the player returns to a random walkable point in the nearest safe area with full health. The current safe area is the placeholder town. Each Game Server loads one config file and one spawn file. The spawn file lists maps, coordinates, enemy counts, roam radius, and enemy attributes such as level, health, mana, defense, defense rate, magic defense, item rate, money rate, aggro radius, leash radius, and move speed. An operator can edit those files while players stay connected, and the Game Server applies a valid change on the next tick. A player attack against a monster rolls Attack Success Rate against Defense Rate, or against Magic Defense for spells. A miss deals no damage. A hit subtracts the monster's Defense from skill damage. Idle enemies roam near home with grid pathfinding. A nearby player pulls aggro: the monster closes in at its own walk speed, walks around walls when the straight line is blocked, attacks, and walks home if the player flees past leash range. Each player only sees other players and monsters inside Area of Interest. Town players use enter 22 / leave 26. Field players and monsters keep enter 40 / leave 46. A viewer sees at most 64 other town players. Field players stay uncapped. When town slots are full, a closer hidden town player replaces the farthest known one. Town movers beyond 8 units replicate at 10 Hz. Field movers keep 20 Hz within 16 units. The placeholder test ground has a readable grid, posts, Shared obstacle walls, and a marked town region around the origin so walking, blocked shots, and the later safe zone stay visible while the camera follows. Combat stays on in that town mark. Player and NPC names stay visible. Monster names appear on hover, target, or combat. Name plates default to a smaller Mu-like cyan name on a translucent dark plate, and the player can change style and size.
- After the early game, power comes from talents and equipment more than raw stats.
- Killing a monster awards Mu-like experience to the last player who hit it. Kill value grows with monster level. The next level costs more as the character rises, and hunting more than 10 levels below the character pays less. The HUD shows level and experience. The award path already uses party range, party bonus, and a level split so later parties can share a kill. Each Game Server can set `expRate` in its config file, so a rate of 10 awards experience 10 times faster on that server. That rate can change while players stay connected. See [Experience](mechanics/experience.md).
- Players start on one customizable character and choose one class at level 10. That lock stays exclusive. A later Class Reset can change the class through a gated cost, then the player switches gear and redistributes talents. Base stats stay the stats for that level. See [Classes](mechanics/classes.md).
- The client presents appearance and placeholder gear on a character visual child. Movement, picking, name plates, and the follow camera stay on the entity root so later mounts and mesh swaps do not rewrite those paths.
- Characters belong to the account and can enter any Game Server. One account has one live character on a Game Server. Closing the client leaves that world.
- Game Servers are independent worlds that can be added to scale the game. Each Game Server generates its own key, registers with Login, and has a configurable name. Each world also has its own live config file for rates, combat timings, and spawns.
- The backend stays cheap to run on a small machine and grows by adding Game Server processes.
- Headless clients use the same protocol as Unity so the live path can be stress tested.

## Current player loop

1. Log in.
2. Choose a Game Server.
3. Create or select a character. Create shows gender, skin, eye, hair color, and hair styles on Universal Base Characters heads wearing the Legacy Peasant outfits. Male styles are Buzz, Part, Long, and Beard. Female styles are Buzz, Part, Long, and Buns. Female Buzz and female Part use fitted meshes so the back of the head stays covered. Create uses a sharp live 3D preview in an idle stance. The preview opens on an upper-body shot of the head and chest, which is also the farthest zoom. Drag the preview left or right to rotate, drag up or down to pan within the upper body, and scroll to zoom in on the face. Skin depth and undertone recolor the head, neck, and exposed outfit skin toward the selected swatch. The preview lights follow the camera so that skin stays readable from every angle. Eye color changes only the irises. Selecting a roster character previews that saved look.
4. Enter the test map. The character stands in idle.
5. Move, attack, gain experience from monster kills, and chat. Town travel walks. Field travel walks, then runs after a few continuous steps. The dark-fantasy chat window sits above the health orb and can be dragged without changing what the character is doing. Enter starts editing in the chat text area when it is idle. A later Enter sends a non-empty line and leaves chat. Plain text is nearby Say. `/w Name message` whispers one character. `/post message` reaches the whole Game Server. Clicks on the chat window do not move the character, and a walk already underway continues. Say, Whisper, Post, and System tabs filter the log, lines use Guild Wars-like channel colors, and while typing in chat, hotkeys stay quiet.

## Mechanics

- [Controls and combat](mechanics/controls-and-combat.md)
- [Skills](mechanics/skills.md)
- [Obstacles and line of sight](mechanics/obstacles-and-los.md)
- [Floating combat text](mechanics/floating-combat-text.md)
- [Spawn and death](mechanics/spawn-and-death.md)
- [Enemy spawns](mechanics/enemy-spawns.md)
- [Enemy roaming](mechanics/enemy-roaming.md)
- [Enemy aggro](mechanics/enemy-aggro.md)
- [Area of Interest](mechanics/area-of-interest.md)
- [Safe zone](mechanics/safe-zone.md)
- [Character creation](mechanics/character-creation.md)
- [Classes and level 10 lock](mechanics/classes.md)
- [Stats and talents](mechanics/stats-and-talents.md)
- [Experience](mechanics/experience.md)
- [Equipment](mechanics/equipment.md)
- [Game Servers](mechanics/game-servers.md)
- [Chat and social](mechanics/chat-and-social.md)

## Later systems

Class trial lock, the level 10 class lock, Class Reset, parties, talents, item plus levels, options, friends, party chat, guild chat, and alliance chat are designed but not fully implemented in the vertical slice. Nearby Say, whisper, post, System notes, and solo kill experience are live.
