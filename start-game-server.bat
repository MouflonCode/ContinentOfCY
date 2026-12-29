@echo off
setlocal
cd /d "%~dp0"

if "%~1"=="" goto usage
if "%~2"=="" goto usage

set "GAME_NAME=%~1"
set "GAME_PORT=%~2"
set "SPAWN_CONFIG=%~3"
set "CONTAINER=continentofcy-game-%GAME_PORT%"
set "VOLUME=continentofcy-key-%GAME_PORT%"
set "CONFIG_DIR=%cd%\Server\config"
set "ITEMS_JSON=%cd%\Shared\items.json"
set "OPTION_POOLS_JSON=%cd%\Shared\item_option_pools.json"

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
    echo Container %CONTAINER% already exists. Stop it before starting %GAME_NAME% again.
    exit /b 1
)

echo Starting %GAME_NAME% on port %GAME_PORT%...
if "%SPAWN_CONFIG%"=="" (
    docker run -d --name "%CONTAINER%" --network continentofcy -p "%GAME_PORT%:%GAME_PORT%" ^
      -v "%VOLUME%:/data" ^
      -v "%CONFIG_DIR%:/app/config:ro" ^
      -v "%ITEMS_JSON%:/app/items.json:ro" ^
      -v "%OPTION_POOLS_JSON%:/app/item_option_pools.json:ro" ^
      -e CY_DB="Host=postgres;Port=5432;Database=continentofcy;Username=cy;Password=cy" ^
      -e GAME_PORT="%GAME_PORT%" ^
      -e GAME_SERVER_NAME="%GAME_NAME%" ^
      -e GAME_SERVER_HOST=127.0.0.1 ^
      -e GAME_SERVER_KEY_PATH=/data/game-server.key ^
      -e GAME_CONFIG=/app/config/default.json ^
      -e ITEM_CATALOG=/app/items.json ^
      -e ITEM_OPTION_POOLS=/app/item_option_pools.json ^
      continentofcy-game
) else (
    docker run -d --name "%CONTAINER%" --network continentofcy -p "%GAME_PORT%:%GAME_PORT%" ^
      -v "%VOLUME%:/data" ^
      -v "%CONFIG_DIR%:/app/config:ro" ^
      -v "%ITEMS_JSON%:/app/items.json:ro" ^
      -v "%OPTION_POOLS_JSON%:/app/item_option_pools.json:ro" ^
      -e CY_DB="Host=postgres;Port=5432;Database=continentofcy;Username=cy;Password=cy" ^
      -e GAME_PORT="%GAME_PORT%" ^
      -e GAME_SERVER_NAME="%GAME_NAME%" ^
      -e GAME_SERVER_HOST=127.0.0.1 ^
      -e GAME_SERVER_KEY_PATH=/data/game-server.key ^
      -e GAME_CONFIG=/app/config/default.json ^
      -e SPAWN_CONFIG="%SPAWN_CONFIG%" ^
      -e ITEM_CATALOG=/app/items.json ^
      -e ITEM_OPTION_POOLS=/app/item_option_pools.json ^
      continentofcy-game
)
if errorlevel 1 (
    echo Failed to start %GAME_NAME%.
    exit /b 1
)

echo.
echo %GAME_NAME%: 127.0.0.1:%GAME_PORT%
echo The Game Server generates its own key and registers with Login.
echo Edit Server\config\default.json or the chosen spawn file to reload that world without dropping players.
echo Wait a few seconds, then refresh the Game Server list in the client.
echo.
echo For another machine, set GAME_SERVER_HOST to an address the player can reach and point CY_DB at this Postgres.
exit /b 0

:usage
echo Usage: start-game-server.bat NAME PORT [SPAWN_CONFIG]
echo Example: start-game-server.bat Lorencia-3 7203
echo Optional SPAWN_CONFIG is a path inside the game image, such as /app/config/spawns/game-1.json
exit /b 1
