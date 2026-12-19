# Stress Bot Join Reset

Status: open. Tackle this in a later run.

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

Goal: make the packed-bot ramp measure Game Server capacity, not the Windows published-port ceiling.

Work in this order:

1. Confirm the signature again on a clean stack: host Login fails, in-network Login succeeds, `wslrelay` socket count is high.
2. Run the same bot join from inside the Docker network, using `LOGIN_HOST=login` and a Game Server host the container can reach. If that climb goes past the current cliff, the Game Server still has headroom.
3. Choose one host-path fix and remeasure:
   - Run the stress bots in Docker on the Compose network.
   - Point host bots at the WSL / container address instead of `127.0.0.1`, if that path bypasses `wslrelay`.
   - Upgrade or reconfigure Docker Desktop / WSL localhost forwarding.
4. Keep the official ramp on the same path a real local Unity client uses, or record both numbers: host-published capacity and in-network capacity.
5. Separately, cap or queue mass-leave position saves so a fleet disconnect cannot exhaust Postgres `max_connections`.

Do not treat a higher bot count as a Game Server win until the join path is no longer reset by `wslrelay`.

## Files

- `run-stress.bat`
- `Tools/StressTest/`
- `Tools/HeadlessClient/BotLogin.cs`
- `Tools/HeadlessClient/BotSession.cs`
- `docs/reports/packed-crowd-stress.md`
