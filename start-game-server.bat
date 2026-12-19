@echo off
setlocal
cd /d "%~dp0"

if "%~1"=="" goto usage
if "%~2"=="" goto usage
if "%~3"=="" goto usage

set "GAME_ID=%~1"
set "GAME_NAME=%~2"
set "GAME_PORT=%~3"
set "SPAWN_CONFIG=%~4"
set "CONTAINER=continentofcy-game-%GAME_ID%"

docker image inspect continentofcy-game >nul 2>&1
if errorlevel 1 (
    echo Game image continentofcy-game was not found. Run start-servers.bat first.
    exit /b 1
)

docker network inspect continentofcy >nul 2>&1
if errorlevel 1 (
    echo Docker network continentofcy was not found. Run start-servers.bat first.
    exit /b 1
)

docker inspect "%CONTAINER%" >nul 2>&1
if not errorlevel 1 (
    echo Container %CONTAINER% already exists. Stop it before starting Game Server %GAME_ID% again.
    exit /b 1
)

echo Starting Game Server %GAME_ID% (%GAME_NAME%) on port %GAME_PORT%...
if "%SPAWN_CONFIG%"=="" (
    docker run -d --name "%CONTAINER%" --network continentofcy -p "%GAME_PORT%:%GAME_PORT%" ^
      -e CY_DB="Host=postgres;Port=5432;Database=continentofcy;Username=cy;Password=cy" ^
      -e GAME_PORT="%GAME_PORT%" ^
      -e GAME_SERVER_ID="%GAME_ID%" ^
      -e GAME_SERVER_NAME="%GAME_NAME%" ^
      -e ATTACK_COOLDOWN_MS=800 ^
      -e MIN_ATTACK_COOLDOWN_MS=250 ^
      -e DEATH_LINGER_MS=2000 ^
      -e RESPAWN_DELAY_MS=5000 ^
      continentofcy-game
) else (
    docker run -d --name "%CONTAINER%" --network continentofcy -p "%GAME_PORT%:%GAME_PORT%" ^
      -e CY_DB="Host=postgres;Port=5432;Database=continentofcy;Username=cy;Password=cy" ^
      -e GAME_PORT="%GAME_PORT%" ^
      -e GAME_SERVER_ID="%GAME_ID%" ^
      -e GAME_SERVER_NAME="%GAME_NAME%" ^
      -e ATTACK_COOLDOWN_MS=800 ^
      -e MIN_ATTACK_COOLDOWN_MS=250 ^
      -e DEATH_LINGER_MS=2000 ^
      -e RESPAWN_DELAY_MS=5000 ^
      -e SPAWN_CONFIG="%SPAWN_CONFIG%" ^
      continentofcy-game
)
if errorlevel 1 (
    echo Failed to start Game Server %GAME_ID%.
    exit /b 1
)

echo.
echo %GAME_NAME%: 127.0.0.1:%GAME_PORT%
echo Add this world to Server\config\game-servers.json, then restart Login:
echo   docker compose restart login
echo Catalog entry:
echo   { "id": %GAME_ID%, "name": "%GAME_NAME%", "host": "127.0.0.1", "port": %GAME_PORT% }
echo.
echo For another machine, set host to an address the player can reach and point CY_DB at this Postgres.
exit /b 0

:usage
echo Usage: start-game-server.bat GAME_SERVER_ID NAME PORT [SPAWN_CONFIG]
echo Example: start-game-server.bat 3 Lorencia-3 7203
echo Optional SPAWN_CONFIG is a path inside the game image, such as /app/config/spawns/game-1.json
exit /b 1
