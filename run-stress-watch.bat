@echo off
setlocal
cd /d "%~dp0"

set "WATCH_BOTS=%~1"
if "%WATCH_BOTS%"=="" set "WATCH_BOTS=400"
set "WATCH_FIELD="
if /I "%~2"=="field" set "WATCH_FIELD=1"
if /I "%STRESS_FIELD%"=="1" set "WATCH_FIELD=1"
set "WATCH_FAILED="
set "WATCH_TOKEN=%RANDOM%%RANDOM%"
set "WATCH_TOKEN_FILE=%TEMP%\continentofcy-stress-watch.token"
> "%WATCH_TOKEN_FILE%" echo %WATCH_TOKEN%

echo Stopping any leftover watch hold...
docker rm -f continentofcy-stress-watch >nul 2>&1

echo Starting Continent Of CY watch stack with a 1 GB Game Server cap...
docker compose -f docker-compose.yml -f docker-compose.stress.yml -f docker-compose.stress-watch.yml up --build -d postgres login game1
if errorlevel 1 goto fail_start

docker compose stop game2 >nul 2>&1

echo Publishing the in-network watch harness...
docker run --rm -v E:/workspace/ContinentOfCY:/src -w /src mcr.microsoft.com/dotnet/sdk:8.0 dotnet publish Tools/StressTest/StressTest.csproj -c Release -o Tools/StressTest/out
if errorlevel 1 (
    echo Failed to publish the watch harness.
    goto fail
)

docker build -f Tools/StressTest/Dockerfile.in-network -t continentofcy-stress-in-network .
if errorlevel 1 (
    echo Failed to build the watch harness image.
    goto fail
)

echo Waiting for Login and Lorencia-1...
call :wait_servers
if errorlevel 1 (
    echo Login or Lorencia-1 did not become ready.
    goto fail
)

echo Placing saved sbot characters for this watch...
if defined WATCH_FIELD goto place_field
echo UPDATE "Characters" c SET "X" = ((c."Id" * 17) %% 45) - 22, "Z" = ((c."Id" * 31) %% 45) - 22 FROM "Accounts" a WHERE a."Id" = c."AccountId" AND a."Username" LIKE 'sbot%%'; | docker exec -i continentofcy-postgres-1 psql -U cy -d continentofcy
if errorlevel 1 (
    echo Failed to place town watch characters.
    goto fail
)
goto place_done

:place_field
echo UPDATE "Characters" c SET "X" = 50, "Z" = 50 FROM "Accounts" a WHERE a."Id" = c."AccountId" AND a."Username" LIKE 'sbot%%'; | docker exec -i continentofcy-postgres-1 psql -U cy -d continentofcy
if errorlevel 1 (
    echo Failed to place field watch characters.
    goto fail
)

:place_done
echo Holding %WATCH_BOTS% bots. Log in with Unity, then press Ctrl+C.
if defined WATCH_FIELD goto hold_field
docker run --rm --name continentofcy-stress-watch --network continentofcy -v /var/run/docker.sock:/var/run/docker.sock -e LOGIN_HOST=login -e GAME_HOST=game1 -e STRESS_WATCH=1 -e STRESS_WATCH_BOTS=%WATCH_BOTS% -e STRESS_JOIN_TIMEOUT_SECONDS=180 continentofcy-stress-in-network
if errorlevel 1 goto hold_stopped
goto hold_done

:hold_field
docker run --rm --name continentofcy-stress-watch --network continentofcy -v /var/run/docker.sock:/var/run/docker.sock -e LOGIN_HOST=login -e GAME_HOST=game1 -e STRESS_WATCH=1 -e STRESS_WATCH_BOTS=%WATCH_BOTS% -e STRESS_JOIN_TIMEOUT_SECONDS=180 -e STRESS_FIELD=1 continentofcy-stress-in-network
if errorlevel 1 goto hold_stopped

:hold_done
goto restore

:hold_stopped
call :owns_watch
if errorlevel 1 goto restore
goto fail

:fail_start
echo Failed to start the watch stack. Make sure Docker is running.
echo Watch failed. Press any key to close.
pause >nul
exit /b 1

:fail
set "WATCH_FAILED=1"

:restore
call :owns_watch
if errorlevel 1 goto restore_skip
echo Restoring the normal Game Server stack...
docker compose up --build -d
del "%WATCH_TOKEN_FILE%" >nul 2>&1
goto restore_done

:restore_skip
echo A newer watch hold took over. Leaving that stack up.

:restore_done
if defined WATCH_FAILED goto fail_pause
exit /b %ERRORLEVEL%

:fail_pause
echo Watch failed. Press any key to close.
pause >nul
exit /b 1

:owns_watch
set "CURRENT_WATCH="
if exist "%WATCH_TOKEN_FILE%" set /p CURRENT_WATCH=<"%WATCH_TOKEN_FILE%"
if /I "%CURRENT_WATCH%"=="%WATCH_TOKEN%" exit /b 0
exit /b 1

:wait_servers
set /a WAIT_TRIES=0
:wait_servers_again
set /a WAIT_TRIES+=1
powershell -NoProfile -Command "try { $login = New-Object System.Net.Sockets.TcpClient; $login.Connect('127.0.0.1', 7100); $login.Close(); $game = New-Object System.Net.Sockets.TcpClient; $game.Connect('127.0.0.1', 7201); $game.Close(); exit 0 } catch { exit 1 }"
if not errorlevel 1 exit /b 0
if %WAIT_TRIES% GEQ 30 exit /b 1
ping -n 3 127.0.0.1 >nul
goto wait_servers_again
