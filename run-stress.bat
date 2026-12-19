@echo off
setlocal
cd /d "%~dp0"

echo Starting Continent Of CY stress stack with a 1 GB Game Server cap...
docker compose -f docker-compose.yml -f docker-compose.stress.yml up --build -d postgres login game1
if errorlevel 1 (
    echo Failed to start the stress stack. Make sure Docker is running.
    exit /b 1
)

docker compose stop game2 >nul 2>&1

echo Running the bot ramp...
dotnet run --project Tools\StressTest\StressTest.csproj -c Release
set "STRESS_EXIT=%ERRORLEVEL%"

echo Restoring the normal Game Server stack...
docker compose up --build -d
exit /b %STRESS_EXIT%
