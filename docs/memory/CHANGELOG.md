# Changelog

## 2026-12-19

- Moved the Unity project into `Client/` and published the repo to `MouflonCode/ContinentOfCY`.
- Added CodeScene MCP config, AGENTS.md, and always-on Cursor rules.
- Added memory and design documentation.
- Implemented Shared binary protocol, Login Server, two Game Servers, PostgreSQL persistence, Docker Compose, and headless bots.
- Implemented the Unity vertical slice: login, Game Server select, character create, test map, click-to-move, right-click attack, and local chat.
- Split duplicated Shared and Login handlers so scored C# files meet the 9.5 Code Health gate.
