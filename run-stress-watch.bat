@echo off
setlocal
cd /d "%~dp0"

set "WATCH_BOTS=%~1"
if "%WATCH_BOTS%"=="" set "WATCH_BOTS=400"
set "WATCH_FIELD="
if /I "%~2"=="field" set "WATCH_FIELD=1"
if /I "%STRESS_FIELD%"=="1" set "WATCH_FIELD=1"

echo Starting Continent Of CY watch stack with a 1 GB Game Server cap...
docker compose -f docker-compose.yml -f docker-compose.stress.yml -f docker-compose.stress-watch.yml up --build -d postgres login game1
if errorlevel 1 (
    echo Failed to start the watch stack. Make sure Docker is running.
    exit /b 1
)

docker compose stop game2 >nul 2>&1

echo Publishing the in-network watch harness...
docker run --rm -v E:/workspace/ContinentOfCY:/src -w /src mcr.microsoft.com/dotnet/sdk:8.0 dotnet publish Tools/StressTest/StressTest.csproj -c Release -o Tools/StressTest/out
if errorlevel 1 (
    echo Failed to publish the watch harness.
    goto restore
)

docker build -f Tools/StressTest/Dockerfile.in-network -t continentofcy-stress-in-network .
if errorlevel 1 (
    echo Failed to build the watch harness image.
    goto restore
)

echo Waiting for Login and Lorencia-1...
timeout /t 6 /nobreak >nul

echo Placing saved sbot characters for this watch...
if defined WATCH_FIELD (
    echo UPDATE "Characters" c SET "X" = 50, "Z" = 50 FROM "Accounts" a WHERE a."Id" = c."AccountId" AND a."Username" LIKE 'sbot%%'; | docker exec -i continentofcy-postgres-1 psql -U cy -d continentofcy
) else (
    echo UPDATE "Characters" c SET "X" = 0, "Z" = 0 FROM "Accounts" a WHERE a."Id" = c."AccountId" AND a."Username" LIKE 'sbot%%'; | docker exec -i continentofcy-postgres-1 psql -U cy -d continentofcy
)

echo Holding %WATCH_BOTS% bots. Log in with Unity, then press Ctrl+C.
if defined WATCH_FIELD (
    docker run --rm --name continentofcy-stress-watch --network continentofcy -v /var/run/docker.sock:/var/run/docker.sock -e LOGIN_HOST=login -e GAME_HOST=game1 -e STRESS_WATCH=1 -e STRESS_WATCH_BOTS=%WATCH_BOTS% -e STRESS_JOIN_TIMEOUT_SECONDS=180 -e STRESS_FIELD=1 continentofcy-stress-in-network
) else (
    docker run --rm --name continentofcy-stress-watch --network continentofcy -v /var/run/docker.sock:/var/run/docker.sock -e LOGIN_HOST=login -e GAME_HOST=game1 -e STRESS_WATCH=1 -e STRESS_WATCH_BOTS=%WATCH_BOTS% -e STRESS_JOIN_TIMEOUT_SECONDS=180 continentofcy-stress-in-network
)

:restore
echo Restoring the normal Game Server stack...
docker compose up --build -d
exit /b %ERRORLEVEL%
