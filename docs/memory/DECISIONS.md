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
- Until later milestones, class lock, talents, item plus levels, and friends exist as design docs only.
