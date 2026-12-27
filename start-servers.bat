@echo off
setlocal
cd /d "%~dp0"

if not "%~1"=="" set "GAME1_NAME=%~1"
if not "%~2"=="" set "GAME2_NAME=%~2"
if "%GAME1_NAME%"=="" set "GAME1_NAME=Lorencia-1"
if "%GAME2_NAME%"=="" set "GAME2_NAME=Lorencia-2"

echo Starting Continent Of CY servers...
echo Game Server 1: %GAME1_NAME%
echo Game Server 2: %GAME2_NAME%
echo.

docker compose up --build -d
if errorlevel 1 (
    echo Failed to start servers. Make sure Docker is running.
    exit /b 1
)

echo.
echo Login:  127.0.0.1:7100
echo %GAME1_NAME%: 127.0.0.1:7201
echo %GAME2_NAME%: 127.0.0.1:7202
echo Extra worlds: start-game-server.bat NAME PORT
echo Live rates and spawns: edit Server\config\game-1.json, game-2.json, or the spawn files. Players stay connected.
echo.
echo Logs: docker compose logs -f
echo Stop: docker compose down
