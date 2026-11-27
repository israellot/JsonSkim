# Why Best Buy filter-and-sort varied on x64

The original EPYC 7763 comparison timed JsonSkim before it reached steady state. JsonSkim was still accelerating in the measurement window, while the hand-written reader had already reached its faster plateau. A follow-up on a native Intel Xeon 6975P-C reproduced that behavior and traced the transition to the .NET tiered JIT installing optimized decoder code. The original VM had no method-load or scheduling trace, so the exact tier switches and any contribution from host contention on that VM remain unmeasured. [Original x64 run](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46005597715) · [Profiling run and raw traces](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46007490520)

![Original iteration timings and the tier promotion in a new traced process](warmup.png)

## Original evidence

All launches read the same 78 preframed products, retained the same 51 keys, and called the same sort. Neither decoder allocated managed memory or recorded a GC in the original BenchmarkDotNet memory measurements. The eight raw workload measurements in each process give the following medians in microseconds per batch. BenchmarkDotNet's published pooled statistics also apply overhead and outlier processing. [Original pilot, warmup and measurement iterations](original-iterations.csv)

| EPYC 7763 | Launch 1 | Launch 2 | Launch 3 |
| --- | ---: | ---: | ---: |
| JsonSkim, filter and sort | 665.9 | 375.4 | 792.5 |
| Hand-written, filter and sort | 514.6 | 510.7 | 506.4 |
| JsonSkim, decode only | 351.3 | 825.0 | 358.2 |
| Hand-written, decode only | 490.2 | 516.1 | 495.2 |

BenchmarkDotNet calibrated while the code was cold. It chose 48 batches per iteration for JsonSkim and 32 for the hand-written decoder. For JsonSkim the five warmups executed 240 batches. Once fast, 48 batches took about 17–18 ms even though the calibration target was 150 ms. JsonSkim launch 1 went from 970 to 354 µs within eight actual iterations. The hand-written reader had already reached 499–515 µs by the final warmup of each launch. The archived EPYC 9V45 repeat selected 1,072 JsonSkim batches per iteration in all three filter-and-sort launches and produced launch medians of 138–142 µs. The repeat changed both hardware and calibration. [Repeat run](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46006158263)

## Controlled x64 experiment

The SDK (10.0.103), runtime (10.0.3), fixture digest, benchmark methods, setup and expected outputs match the earlier study. All the following controls ran sequentially on one Xeon VM without a profiler. The central values are BenchmarkDotNet's pooled medians in µs per batch. Ranges in parentheses are medians of the eight raw actual iterations in each independent process. [All launch measurements](controls.csv)

| Configuration | Launches per decoder | JsonSkim | Hand-written |
| --- | ---: | ---: | ---: |
| Original adaptive pilot, 5 warmups | 4 | 222.9 (220–227) | 772.8 (766–954) |
| Fixed 48 batches, 5 warmups | 5 | 530.9 (228–545) | 306.3 (305–314) |
| Same short run, tiered compilation disabled | 5 | 411.0 (410–413) | 724.7 (724–726) |
| Same short run, dynamic PGO disabled | 5 | 469.9 (462–480) | 400.3 (396–416) |
| Fixed 48 batches, 256 warmups | 4 | 219.5 (218–224) | 305.5 (300–309) |
| Fixed 1,024 batches, 12 warmups | 4 | 217.0 (217–219) | 305.6 (305–307) |

Holding the 48-batch iteration size constant and increasing only warmup removed the large JsonSkim spread. Turning off tiering also removed the spread, while changing the throughput of both libraries. Disabling only dynamic PGO reduced the spread in this experiment but did not reproduce warmed default performance. The original adaptive settings also made the hand-written decoder unstable on this Xeon. Which decoder appears stable depends on when its hot methods are promoted relative to the measurement window. [Runtime tiering settings](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/compilation)

## Where the transition occurred

Four additional processes ran the original benchmark entry points with EventPipe enabled, 48 batches per iteration, five warmups and 60 actual iterations. BenchmarkDotNet iteration markers, runtime method-load events and managed stack samples shared one clock. All four traces decoded with zero reported lost events. The following medians use only full actual iterations entirely before or after the indicated method's optimized code load. Times are relative to the first actual iteration. [Tier events](promotions.csv) · [Traced iterations](traced-iterations.csv) · [Inclusive sample counts](sampled-stacks.csv)

| Traced worker | Hot method | Tier 1 load | Before, µs | After, µs |
| --- | --- | ---: | ---: | ---: |
| JsonSkim 4012 | Generated product reader | +234 ms | 561.2 (7 iterations) | 225.3 (52) |
| JsonSkim 4025 | Generated product reader | −7 ms | Already promoted | 230.7 (60) |
| Hand-written 4035 | ManualDecoder.Product | −63 ms | Already promoted | 315.5 (60) |
| Hand-written 4045 | ManualDecoder.Product | +246 ms | 517.8 (9 iterations) | 319.5 (51) |

In worker 4012 the generated entry point received optimized code at +207 ms and the inner generated product reader at +234 ms. Several helpers were also recompiled. Across the two JsonSkim workers, the managed sort helper appeared in 12 of 1,330 benchmark-thread samples during actual iterations. In worker 4012 the optimized inner reader accounted for 402 of 524 first-resolved managed frames after promotion, including any code inlined into it. The decode-only control independently shows the original instability without sorting. These are managed stack samples; the experiment does not isolate a single instruction or explain every individual spike. [EventPipe overview](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/eventpipe)

The [current fixture comparison](../README.md#results) uses 1,024 batches per iteration, 12 warmups and multiple fresh launches with normal tiering enabled. That produced closely grouped process medians and approximately 222 ms of JsonSkim work per measurement on the Xeon. Preserve the original short-run results as evidence of warmup sensitivity.

## Reproduction

Run from the solution root on native Linux x64 with the pinned SDK and jq. The runner builds and verifies the existing benchmark, records available host counters, then performs the six timing controls and the independent traced runs. The trace decoder writes a JSON file beside each trace. [Experiment runner](../../../tools/benchmarks/BestBuyProfile/run.sh) · [Trace decoder](../../../tools/benchmarks/BestBuyProfile/Program.cs)

```sh
bash tools/benchmarks/BestBuyProfile/run.sh artifacts/bestbuy-profile/repro
dotnet run -c Release --project tools/benchmarks/BestBuyProfile -- \
  artifacts/bestbuy-profile/repro/trace/*.nettrace
```
