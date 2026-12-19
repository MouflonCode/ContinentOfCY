# Decisions

- Unity 6 URP client in `Client/`.
- Custom C# backend in `Server/`.
- Shared protocol targets `netstandard2.1`.
- Game worlds are named **Game Servers**.
- Characters persist on the account and can enter any Game Server.
- Docker is required for Shared and Server build/run.
- Code Health minimum is 9.5.
- Vertical slice uses placeholder art with a URP Lit material so player builds do not strip the default primitive shader.
- The client camera always follows the local character. F10 toggles right-drag rotate and wheel zoom. A short right click remains the skill/attack button.
- Movement presentation is client-smoothed: local click-to-move is predicted immediately, remote entities interpolate between authoritative snapshots, and the Game Server remains the source of truth.
- Local reconciliation ignores small late snapshots so arrival and combat do not yank the character backward.
- Non-local entities show a client-side health bar from authoritative spawn and combat HP. The bar hides at 0 HP.
- Player and NPC name plates stay visible. Monster names appear on hover, while targeted, or briefly after combat, and hide at 0 HP.
- Name plates default to a modern card style. Players can cycle Modern, Minimal, and Classic, and choose S/M/L size. The choice is remembered on the client.
- Until later milestones, class lock, talents, item plus levels, and friends exist as design docs only.
