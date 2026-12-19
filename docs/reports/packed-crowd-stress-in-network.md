# Packed Crowd Stress Report: In-Network Bots

Generated: 2026-12-20 01:22:15

## Findings

The 1 GB packed-bot ramp, with bots joining on the Docker network, confirmed **338** concurrent bots as playable. Confirm hold at 338: tick p95 **46.22 ms**, max 52.96 ms, Game Server CPU **48.48%**, Docker RAM **130.3 MiB**, working set **155.5 MiB**.

Playable means the Game Server stayed up, stayed under 90% of the 1 GB cap, kept every expected bot online, and held tick p95 at or under 50 ms.

This run avoided the Windows `wslrelay` published-port join reset in [stress-bot-join-reset.md](stress-bot-join-reset.md). Bots logged in at `login:7100` and entered Lorencia-1 at `game1:7201`. The old host-path cliff around 247 bots did not appear. 256 and 328 both held healthy.

The ramp stopped on Game Server tick lag. 339 failed with tick p95 52.67 ms. RAM stayed near 131 MiB against the 1 GB cap. CPU at the confirm hold was under 50%.

| Measure | Result |
| --- | --- |
| Confirmed playable max | 338 bots |
| Highest healthy tick p95 | 46.22 ms at 338 bots |
| Confirm hold at 338 | p95 46.22 ms, CPU 48.48%, Docker RAM 130.3 MiB |
| First failed climb | 364 bots, tick lag p95 74.69 ms |
| Next failed steps | 346, 341, 339, all tick lag |
| Join reset | none |
| Game Server crash or OOM | none on this capped ramp |

## Problems

1. **Tick lag at 339.** `339` bots held with p95 52.67 ms, just over the 50 ms playable line. 338 confirmed healthy.

2. **First unbounded climb froze the tick.** An earlier in-network ramp the same night held 256, then jumped toward 512. Online players reached 406 with lag, then the Game Server stopped completing ticks at `online=303` (`ticks=0`, `lag=1`). That search was stopped and the Game Server was restarted. The measured ramp then capped the climb at 400 bots so the binary search stayed near the tick-lag line.

3. **Host published-port capacity is still a separate number.** Local Unity clients still use `127.0.0.1`. That path remains limited by the open `wslrelay` join reset.

## Steps

| Bots | Result | Detail | p95 ms | max ms | Working set MiB | Docker MiB | CPU % |
| ---: | --- | --- | ---: | ---: | ---: | ---: | ---: |
| 8 | ok | healthy | 0.62 | 0.79 | 115.4 | 92.3 | 4.53 |
| 16 | ok | healthy | 0.89 | 0.89 | 129.1 | 104.9 | 3.29 |
| 32 | ok | healthy | 2.03 | 2.22 | 130.2 | 106.3 | 3.98 |
| 64 | ok | healthy | 2.52 | 2.94 | 134.2 | 110.3 | 6.03 |
| 128 | ok | healthy | 6.91 | 7.79 | 134.8 | 111.2 | 12.37 |
| 256 | ok | healthy | 18.45 | 24.50 | 143.2 | 121.3 | 29.79 |
| 328 | ok | healthy | 33.04 | 37.21 | 151.3 | 128.9 | 46.12 |
| 364 | fail | tick lag p95 74.69 ms | 74.69 | 74.69 | 152.1 | 129.2 | 56.72 |
| 346 | fail | tick lag p95 50.73 ms | 50.73 | 62.00 | 155.2 | 130.7 | 57.60 |
| 337 | ok | healthy | 39.32 | 44.77 | 155.5 | 130.8 | 45.23 |
| 341 | fail | tick lag p95 66.39 ms | 66.39 | 66.39 | 155.5 | 131.3 | 49.02 |
| 339 | fail | tick lag p95 52.67 ms | 52.67 | 63.90 | 155.5 | 131.2 | 60.67 |
| 338 | ok | healthy | 41.59 | 57.05 | 155.5 | 131.2 | 51.53 |
| 338 | ok | confirm hold healthy | 46.22 | 52.96 | 155.5 | 130.3 | 48.48 |

## Method

- Stack: `docker-compose.yml` + `docker-compose.stress.yml` + `docker-compose.stress-in-network.yml`
- Game Server capped at 1 GB, `TICK_STATS=1`, advertised host `game1`
- Stress harness ran in a container on the `continentofcy` network with `LOGIN_HOST=login`
- Postgres `max_connections` raised to 500 for this run so fleet disconnect could finish
- Climb capped at 400 bots after the earlier 512 jump froze the tick
- Bots spawn packed around the origin and walk inside Area of Interest
- Each step warms up, holds, then samples tick logs plus Docker CPU and RAM
