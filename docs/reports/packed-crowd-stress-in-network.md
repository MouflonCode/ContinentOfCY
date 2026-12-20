# Packed Crowd Stress Report: In-Network Town Bots

Generated: 2026-12-20 14:03:00

## Findings

The 1 GB packed-town ramp, with bots joining on the Docker network, confirmed **502** concurrent bots as playable. Confirm hold at 502: tick p95 **42.06 ms**, max 46.91 ms, Game Server CPU **62.10%**, Docker RAM **105.4 MiB**, working set **157.8 MiB**.

Playable means the Game Server stayed up, stayed under 90% of the 1 GB cap, kept every expected bot online, and held tick p95 at or under 50 ms.

This run used event-driven Area of Interest, the town-only 64-player cap, reverse observer lists, and town move rates: self, lock target, stops, and town movers within 8 units stay at 20 Hz; other known town movers go out at 10 Hz. Packed town bots walk in `[-5, 5]`, so they sit inside 16 units of each other and the 8-unit town full-rate radius is what lets the 10 Hz path fire. Bots logged in at `login:7100` and entered Lorencia-1 at `game1:7201`. The Windows `wslrelay` published-port join reset did not appear.

The previous in-network packed ramp confirmed 399 bots before event-driven Area of Interest and the town-only cap. The packed-crowd replication ramp confirmed 213 bots. This town run is higher than both, and it beats the 213 success floor.

| Measure | Result |
| --- | --- |
| Confirmed playable max | 502 bots |
| Highest healthy tick p95 | 43.28 ms at 496 bots |
| Confirm hold at 502 | p95 42.06 ms, CPU 62.10%, Docker RAM 105.4 MiB |
| 128-bot p95 | 7.27 ms |
| First failed climb | 504 bots, tick lag p95 52.99 ms |
| Confirm fail | 503 bots, tick lag p95 67.49 ms |
| Join reset | none |
| Game Server crash or OOM | none |

Tick breakdown during the 502-bot confirm hold averaged about AOI sync 12.1 ms, move enqueue 4.2 ms, and flush 7.0 ms. AOI sync was the largest of those three slices.

## Comparison

| Run | Confirmed bots | 128-bot p95 |
| --- | ---: | ---: |
| Packed-crowd replication | 213 | 19.04 ms |
| Packed-town tick recovery | 399 | 7.41 ms |
| This town move-rate run | 502 | 7.27 ms |

Packed town confirm rose from 399 to 502 after town movers beyond 8 units dropped to 10 Hz. Field packed capacity is a separate number; see [packed-field-stress-in-network.md](packed-field-stress-in-network.md).

## Problems

1. **Tick lag at 504 and on the 503 confirm hold.** 504 failed with p95 52.99 ms. 503 passed a normal hold, then failed the confirm hold with p95 67.49 ms. 502 held the confirm with p95 42.06 ms.

2. **Host published-port capacity is still a separate number.** Local Unity clients still use `127.0.0.1`. That path remains limited by the open `wslrelay` join reset. To look at a packed crowd, run `run-stress-watch.bat`. That hold keeps bots on the Docker network and leaves Lorencia-1 advertised as `127.0.0.1`.

## Steps

| Bots | Result | Detail | p95 ms | max ms | Working set MiB | Docker MiB | CPU % |
| ---: | --- | --- | ---: | ---: | ---: | ---: | ---: |
| 8 | ok | healthy | 1.47 | 1.47 | 117.9 | 64.3 | 5.05 |
| 16 | ok | healthy | 1.06 | 1.06 | 130.1 | 75.7 | 3.39 |
| 32 | ok | healthy | 1.75 | 2.42 | 131.0 | 76.6 | 4.34 |
| 64 | ok | healthy | 5.83 | 5.99 | 135.0 | 80.9 | 7.93 |
| 128 | ok | healthy | 7.27 | 7.87 | 135.4 | 81.5 | 12.06 |
| 256 | ok | healthy | 16.42 | 21.45 | 147.4 | 94.5 | 27.84 |
| 328 | ok | healthy | 29.25 | 29.25 | 148.1 | 94.9 | 37.70 |
| 364 | ok | healthy | 34.19 | 35.01 | 148.7 | 95.6 | 46.98 |
| 382 | ok | healthy | 30.57 | 35.09 | 152.1 | 99.5 | 51.46 |
| 391 | ok | healthy | 31.88 | 32.92 | 152.7 | 100.5 | 48.05 |
| 395 | ok | healthy | 30.67 | 32.76 | 152.7 | 99.8 | 48.60 |
| 397 | ok | healthy | 29.50 | 31.28 | 152.7 | 99.9 | 45.98 |
| 398 | ok | healthy | 24.43 | 45.10 | 152.7 | 99.9 | 41.66 |
| 399 | ok | healthy | 31.49 | 40.57 | 153.1 | 100.4 | 50.93 |
| 399 | ok | healthy | 31.99 | 31.99 | 154.2 | 101.4 | 45.68 |
| 400 | ok | healthy | 26.43 | 28.78 | 152.2 | 99.4 | 46.77 |
| 425 | ok | healthy | 29.84 | 30.79 | 155.1 | 102.7 | 50.41 |
| 437 | ok | healthy | 29.55 | 44.02 | 155.8 | 103.5 | 51.36 |
| 443 | ok | healthy | 30.02 | 34.55 | 155.5 | 104.1 | 50.27 |
| 446 | ok | healthy | 31.01 | 32.09 | 155.4 | 103.7 | 51.37 |
| 448 | ok | healthy | 30.31 | 33.07 | 155.2 | 104.2 | 50.97 |
| 449 | ok | healthy | 39.40 | 42.87 | 155.0 | 104.0 | 52.15 |
| 449 | ok | healthy | 32.66 | 38.63 | 155.1 | 104.5 | 51.61 |
| 450 | ok | healthy | 33.83 | 35.23 | 155.8 | 103.1 | 57.35 |
| 481 | ok | healthy | 38.06 | 38.69 | 156.4 | 103.3 | 64.22 |
| 496 | ok | healthy | 43.28 | 46.09 | 156.4 | 103.7 | 72.17 |
| 504 | fail | tick lag p95 52.99 ms | 52.99 | 52.99 | 156.5 | 103.8 | 70.36 |
| 500 | ok | healthy | 41.03 | 51.36 | 157.5 | 104.1 | 70.46 |
| 502 | ok | healthy | 39.09 | 51.28 | 158.9 | 105.7 | 63.22 |
| 503 | ok | healthy | 36.90 | 47.08 | 157.7 | 104.7 | 67.34 |
| 503 | fail | confirm hold tick lag p95 67.49 ms | 67.49 | 67.49 | 157.8 | 104.8 | 64.37 |
| 502 | ok | confirm hold healthy | 42.06 | 46.91 | 157.8 | 105.4 | 62.10 |

The first climb stopped at 399 because `STRESS_MAX_BOTS=400`. 399 stayed healthy, so later searches raised the cap to 450 and then 512.

## Method

- Stack: `docker-compose.yml` + `docker-compose.stress.yml` + `docker-compose.stress-in-network.yml`
- Game Server capped at 1 GB, `TICK_STATS=1`, advertised host `game1`
- Game Server image included event-driven Area of Interest, the town-only 64-player cap, and the 8-unit town full-rate radius
- Stress harness ran in a container on the `continentofcy` network with `LOGIN_HOST=login`
- Postgres `max_connections` was 500 through 449 bots and 800 for the search above 450
- This confirm used bots packed around the origin walking inside `[-5, 5]`. Later town stress walks radius 22 inside Shared `TownBounds` so Area of Interest, the town cap, and the 8-unit full-rate radius are exercised across the safe zone.
- Each step warms up, holds, then samples tick logs plus Docker CPU and RAM
- Confirm hold is twice the normal hold
- Game Server tests before the ramp: 88 passed
