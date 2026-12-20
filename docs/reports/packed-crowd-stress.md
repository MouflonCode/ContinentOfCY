# Packed Crowd Stress Report

Generated: 2026-12-19 22:43:26

## Findings

The 1 GB packed-bot ramp confirmed **247** concurrent bots as playable. Confirm hold at 247: tick p95 **25.51 ms**, max 28.03 ms, Game Server CPU **33.88%**, Docker RAM **110.1 MiB**, working set **148.3 MiB**.

Playable means the Game Server stayed up, stayed under 90% of the 1 GB cap, kept every expected bot online, and held tick p95 at or under 50 ms.

The old 48-bot tick cliff is gone. After the batched session flush, tick time stayed well under 50 ms through 247 bots. RAM and CPU were not the limiter. The ramp stopped because new bots could not finish joining. The later diagnosis is in [stress-bot-join-reset.md](stress-bot-join-reset.md): host Login through the Windows Docker published-port path is reset once `wslrelay` is already holding a few hundred sockets. The 2026-12-20 in-network ramps avoided that reset. The latest town result is in [packed-crowd-stress-in-network.md](packed-crowd-stress-in-network.md). The latest field result is in [packed-field-stress-in-network.md](packed-field-stress-in-network.md).

| Measure | Result |
| --- | --- |
| Confirmed playable max | 247 bots |
| Highest healthy tick p95 | 30.81 ms at 240 bots |
| Confirm hold at 247 | p95 25.51 ms, CPU 33.88%, Docker RAM 110.1 MiB |
| First failed climb | 256 bots, join reset |
| Next failed step | 248 bots, join reset |
| Game Server crash or OOM | none |
| Tick lag on a successful hold | none |

## Problems

1. **Join reset at 256.** `sbot175` failed with `Unable to read data from the transport connection: An existing connection was forcibly closed by the remote host.` The Game Server stayed up. Tail logs from that step show online players climbing only to 247, so the world never held 256 packed bots.

2. **Join reset at 248.** `sbot248` failed with the same connection reset. Game Server tail logs from that step then show `online=248` and healthy ticks around 16-20 ms p95. The harness still counted 248 as a fail because the bot socket died during join. 248 may be holdable after join, but this ramp did not confirm it.

3. **Earlier 95-bot cap was a harness bug.** A failed join left a dead bot handle in the fleet, so later steps kept reporting `sbot88 failed to join`. The fleet now drops failed joins and retries. That is why this ramp climbed past 95.

4. **No tick-lag or memory ceiling was reached.** Successful holds never marked `lag=1`. Docker RAM peaked near 111 MiB against a 1 GB cap. CPU peaked at 34% on a healthy hold.

5. **Docker Desktop restore noise.** After the ramp, `run-stress.bat` printed `http2: server: error reading preface from client` while restoring the normal stack. The stack still came back.

## Steps

| Bots | Result | Detail | p95 ms | max ms | Working set MiB | Docker MiB | CPU % |
| ---: | --- | --- | ---: | ---: | ---: | ---: | ---: |
| 8 | ok | healthy | 0.95 | 0.95 | 122.4 | 71.2 | 2.13 |
| 16 | ok | healthy | 1.37 | 1.37 | 129.1 | 78.3 | 3.53 |
| 32 | ok | healthy | 1.75 | 1.88 | 131.4 | 83.8 | 3.09 |
| 64 | ok | healthy | 3.37 | 3.79 | 133.3 | 89.3 | 5.37 |
| 128 | ok | healthy | 8.45 | 10.68 | 129.7 | 88.4 | 12.29 |
| 256 | fail | sbot175 failed to join: connection forcibly closed | 0.00 | 0.00 | 0.0 | 102.1 | 28.90 |
| 192 | ok | healthy | 15.78 | 16.09 | 148.1 | 110.5 | 20.69 |
| 224 | ok | healthy | 20.46 | 24.03 | 149.4 | 111.2 | 33.22 |
| 240 | ok | healthy | 30.81 | 30.81 | 147.7 | 109.4 | 34.00 |
| 248 | fail | sbot248 failed to join: connection forcibly closed | 0.00 | 0.00 | 0.0 | 109.5 | 28.28 |
| 244 | ok | healthy | 23.11 | 24.40 | 148.2 | 109.6 | 29.83 |
| 246 | ok | healthy | 27.76 | 28.65 | 148.2 | 109.8 | 32.22 |
| 247 | ok | healthy | 29.52 | 32.92 | 148.2 | 109.9 | 30.81 |
| 247 | ok | confirm hold healthy | 25.51 | 28.03 | 148.3 | 110.1 | 33.88 |

## Method

- Stack: `run-stress.bat`, Game Server capped at 1 GB, `TICK_STATS=1`
- Bots spawn packed around the origin and walk inside Area of Interest
- Each step warms up, holds, then samples tick logs plus Docker CPU and RAM
- Game Server tests before the ramp: 56 passed
