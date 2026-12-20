# Stress Bot Join Reset

Status: open for the Windows host published-port path. The 2026-12-20 in-network ramp measured Game Server capacity without this reset. See [packed-crowd-stress-in-network.md](packed-crowd-stress-in-network.md).

The packed-bot ramp stops because new bots cannot finish joining. The Game Server stays up. Tick time, CPU, and RAM stay healthy. The join socket is reset on the Windows Docker published-port path.

## Symptom

`run-stress.bat` holds a packed crowd, then a later bot fails with:

```text
Unable to read data from the transport connection: An existing connection was forcibly closed by the remote host.
```

The latest official ramp confirmed 247 playable bots. 248 and 256 failed on that reset. Later repros moved the cliff: 213, 244, 247, and 249. The number tracks how many forwarded sockets Windows is already holding.

The harness reports a join failure. The failing bot never reaches the Game Server.

## Root cause

Bots on the Windows host talk to Login at `127.0.0.1:7100` and to the Game Server at `127.0.0.1:7201`. Docker Desktop publishes those ports through WSL. On this machine that path is owned by `wslrelay`.

Once a few hundred published-port connections are already open, a new Login connection can complete the TCP handshake and then get reset while the bot waits for `AuthResponse`. Login itself is still healthy. A client on the Docker network can still authenticate to `login:7100` at the same moment.

This is a local Docker Desktop / WSL localhost-forwarding limit. It is not a Game Server tick, memory, or protocol failure.

## Evidence

Clean repro on 2026-12-19, 1 GB Game Server, baseline online 0:

1. Hold 200 bots, then add one bot at a time.
2. Joins succeed through 213 online players.
3. The next bot fails in `BotLogin.AuthenticateAsync` while waiting for `AuthResponse` after `RegisterRequest`.
4. At that same moment:
   - Host login through `127.0.0.1:7100` is reset.
   - Login from inside the Docker network to `login:7100` returns `LOGIN_OK`.
   - Postgres has 19 connections. `max_connections` is 100.
   - Game Server tick is healthy, `online=213`.
   - `wslrelay` holds 218 established sockets.
   - Login logs show no new `Login client ended` line.
5. After the bots disconnect, host login works again.

Phase-logged probes also failed on Login, not on `JoinWorldRequest`. Stack:

```text
TcpGameConnection.ReceiveAsync
BotTransport.WaitForAsync
BotLogin.AuthenticateAsync
BotLogin.EnterAsync
```

## Environment

- Windows 10.0.26300
- Docker Desktop 4.41.2
- Docker Engine 28.1.1
- WSL engine enabled
- `UseVpnkit`: true
- Login published on 7100, Lorencia-1 on 7201
- Stress bots run on the Windows host and connect to `127.0.0.1`

## Ruled out

- Game Server crash or OOM
- Tick lag on a successful hold
- 1 GB RAM cap
- CPU saturation
- Container file-descriptor limit
- Listen backlog
- Postgres exhaustion during the join itself
- Login application rejection of the account

## Related later failure

When a large fleet disconnects at once, each leave saves position through its own DbContext. Postgres then logs `sorry, too many clients already`.

That showed up at the end of the 22:43 official ramp and at the end of the later repros. It is a real mass-disconnect bug. It is separate from the join reset. The join reset happens while the crowd is still held, and Postgres is not full at that moment.

## How to reproduce

1. Start the stress stack with `run-stress.bat`, or start the 1 GB Game Server and run `Tools/StressTest`.
2. Hold about 200 packed bots.
3. Add bots one at a time until a new bot fails.
4. While the crowd is still held, try Login from the host and from the Docker network:
   - Host: connect to `127.0.0.1:7100`
   - Docker network: connect to `login:7100`
5. Count `wslrelay` established sockets and Game Server `online=`.

A host Login reset plus a successful in-network Login is the signature of this issue.

## Next run

The 2026-12-20 run took the in-network path. Host Windows could not reach container IPs. WSL Ubuntu could not reach them either. A container on `continentofcy` reached `login:7100` and `game1:7201`.

Bots ran inside Docker with `LOGIN_HOST=login`. Lorencia-1 advertised `GAME_SERVER_HOST=game1` so the enter response pointed at a host the bot container could reach. That climb passed the old 247-bot published-port cliff. The latest in-network town result is in [packed-crowd-stress-in-network.md](packed-crowd-stress-in-network.md). The latest in-network field result is in [packed-field-stress-in-network.md](packed-field-stress-in-network.md).

A local Unity client can watch an in-network crowd without taking the host published-port path for the bots. `run-stress-watch.bat` keeps bots on the Docker network, bots connect with `GAME_HOST=game1`, and Lorencia-1 still advertises `127.0.0.1`. A host join succeeded while 32 watch bots were held.

Still open:

1. Host-path fix for local Unity clients and `run-stress.bat`, which still join through `127.0.0.1` and `wslrelay`.
2. Record both numbers on later official ramps: host-published capacity and in-network capacity.
3. Cap or queue mass-leave position saves so a fleet disconnect cannot exhaust Postgres `max_connections`. This in-network run raised Postgres to 500 connections for the measurement.

Do not treat a higher bot count as a Game Server win until the join path is no longer reset by `wslrelay`.

## Files

- `run-stress.bat`
- `Tools/StressTest/`
- `Tools/HeadlessClient/BotLogin.cs`
- `Tools/HeadlessClient/BotSession.cs`
- `docs/reports/packed-crowd-stress.md`
- `docs/reports/packed-crowd-stress-in-network.md`
- `docker-compose.stress-in-network.yml`
- `docker-compose.stress-watch.yml`
- `run-stress-watch.bat`
- `Tools/StressTest/Dockerfile.in-network`
- `Tools/StressTest/StressWatch.cs`
