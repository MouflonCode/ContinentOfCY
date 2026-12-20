# Packed Field Stress Report: In-Network Bots

Generated: 2026-12-20 14:03:03

## Findings

The 1 GB packed-field ramp, with bots joining on the Docker network, confirmed **128** concurrent bots as playable. Confirm hold at 128: tick p95 **44.82 ms**, max 47.36 ms, Game Server CPU **76.90%**, Docker RAM **111.9 MiB**, working set **161.3 MiB**.

Playable means the Game Server stayed up, stayed under 90% of the 1 GB cap, kept every expected bot online, and held tick p95 at or under 50 ms.

This run used the same Game Server as the town ramp: event-driven Area of Interest, town-only 64-player cap, and field move rates that keep the 16-unit full-rate rule. Field visibility stayed uncapped. Existing `sbot` characters were persisted to `(50, 50)` before the climb so they spawned in the field. `STRESS_FIELD=1` walked bots around `(50, 50)` in a 10-unit box and waited 16 seconds after each join so a newly created character could leave town before the hold sample.

The matching town packed ramp confirmed 502 bots. Field packed capacity is lower because every field bot can see every other nearby field bot.

| Measure | Result |
| --- | --- |
| Confirmed playable max | 128 bots |
| Highest healthy tick p95 | 49.39 ms at 128 bots |
| Confirm hold at 128 | p95 44.82 ms, CPU 76.90%, Docker RAM 111.9 MiB |
| First failed climb | 256 bots, tick lag p95 255.17 ms |
| Confirm fail | 129 bots, tick lag p95 55.78 ms |
| Join reset | none |
| Game Server crash or OOM | none |

Tick breakdown during the 128-bot confirm hold averaged about AOI sync 32.8 ms, move enqueue 1.4 ms, and flush 1.7 ms. Uncapped field visibility made AOI sync the limiter.

## Comparison

| Run | Confirmed bots | 128-bot p95 |
| --- | ---: | ---: |
| Town packed, this session | 502 | 7.27 ms |
| Field packed, this session | 128 | 44.82 ms |

Town packed capacity is higher because a town viewer sees at most 64 other town players. Field packed capacity stays near the 50 ms tick budget at 128 bots.

## Problems

1. **Tick lag from 130 bots upward.** 256, 192, 160, 144, 136, 132, and 130 all failed on tick lag. 129 passed a normal hold, then failed the confirm hold. 128 held the confirm with p95 44.82 ms.

2. **New characters still spawn at the origin.** The harness waits for field relocate after join. Existing stress characters spawned at `(50, 50)` after the persist step.

## Steps

| Bots | Result | Detail | p95 ms | max ms | Working set MiB | Docker MiB | CPU % |
| ---: | --- | --- | ---: | ---: | ---: | ---: | ---: |
| 8 | ok | healthy | 1.05 | 1.05 | 171.8 | 121.1 | 2.04 |
| 16 | ok | healthy | 1.12 | 1.34 | 174.8 | 124.3 | 4.21 |
| 32 | ok | healthy | 2.34 | 3.08 | 174.6 | 124.1 | 4.13 |
| 64 | ok | healthy | 7.70 | 9.39 | 174.5 | 124.2 | 13.68 |
| 128 | ok | healthy | 49.39 | 49.39 | 154.2 | 104.7 | 71.02 |
| 256 | fail | tick lag p95 255.17 ms | 255.17 | 266.13 | 158.8 | 110.0 | 102.55 |
| 192 | fail | tick lag p95 126.05 ms | 126.05 | 153.06 | 163.6 | 115.2 | 101.74 |
| 160 | fail | tick lag p95 82.61 ms | 82.61 | 89.53 | 163.7 | 114.9 | 102.15 |
| 144 | fail | tick lag p95 55.33 ms | 55.33 | 64.70 | 160.4 | 111.5 | 100.80 |
| 136 | fail | tick lag p95 65.12 ms | 65.12 | 65.12 | 160.8 | 111.8 | 88.17 |
| 132 | fail | tick lag p95 52.19 ms | 52.19 | 59.05 | 161.7 | 112.4 | 84.80 |
| 130 | fail | tick lag p95 75.18 ms | 75.18 | 75.18 | 161.7 | 112.2 | 87.72 |
| 129 | ok | healthy | 41.25 | 41.25 | 161.4 | 112.0 | 73.09 |
| 129 | fail | confirm hold tick lag p95 55.78 ms | 55.78 | 62.49 | 161.3 | 112.0 | 76.34 |
| 128 | ok | confirm hold healthy | 44.82 | 47.36 | 161.3 | 111.9 | 76.90 |

## Method

- Stack: `docker-compose.yml` + `docker-compose.stress.yml` + `docker-compose.stress-in-network.yml`
- Game Server capped at 1 GB, `TICK_STATS=1`, advertised host `game1`
- Stress harness ran in a container on the `continentofcy` network with `LOGIN_HOST=login` and `STRESS_FIELD=1`
- Postgres `max_connections` was 800 for this run
- Existing `sbot` characters were persisted to `(50, 50)` before the climb
- Field bots walk around `(50, 50)` in `[45, 55]`, outside `TownBounds`
- Each step relocates for 16 seconds, warms up, holds, then samples tick logs plus Docker CPU and RAM
- Confirm hold is twice the normal hold
- Game Server tests before the ramp: 88 passed
