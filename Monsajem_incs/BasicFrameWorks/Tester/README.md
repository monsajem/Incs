# Timing and StreamLoger diagnostics

## Purpose

Tester contains two diagnostic utilities in the Monsajem_Incs.TimeingTester namespace:

- Timing measures the elapsed time of an Action or Func<Task> and accumulates total, average, and invocation count by method name.
- StreamLoger records the serialized delegate and whether it completed successfully into a supplied stream. DebugStream reads the records back for inspection.

These tools are lightweight diagnostics, not a replacement for BenchmarkDotNet or a production telemetry system.

## Measure a synchronous action

    using Monsajem_Incs.TimeingTester;
    using System;

    Timing.run(() =>
    {
        var sum = 0;
        for (int i = 0; i < 100_000; i++)
            sum += i;
    }, "sum-loop");

    Console.WriteLine(Timing.GetInfos());

The optional method name groups measurements under a stable label. If omitted, the synchronous overload uses the current stack trace as the label.

## Measure an asynchronous action

    using Monsajem_Incs.TimeingTester;
    using System.Threading.Tasks;

    await Timing.run(async () =>
    {
        await Task.Delay(50);
    });

The asynchronous overload records the method name from the delegate's declaring type and method.

GetInfos returns accumulated total time, average time, and total invocation count for each recorded method. The counters are process-global static state; reset behavior is not currently exposed by this class.

## Record an action to a stream

    using Monsajem_Incs.TimeingTester;
    using System.IO;

    StreamLoger.Stream = new MemoryStream();

    StreamLoger.run(() =>
    {
        // Perform the action being diagnosed.
    });

    StreamLoger.DebugStream(record =>
    {
        Console.WriteLine("Completed safely: " + record.IsSafe);
    });

The caller must assign a readable, writable, seekable stream before calling StreamLoger.run. The log stores the serialized delegate and a completion flag. DebugStream passes each deserialized Action and its IsSafe flag to the callback; it does not automatically replay the action.

## Important cautions

- Timing is a simple Stopwatch-based diagnostic. Warm-up, JIT compilation, GC, scheduling, and measurement overhead affect results. Use repeatable benchmark tooling for performance claims.
- StreamLoger uses a static Stream and serializes delegates. Only read logs created by trusted code and protect the backing stream from tampering.
- The recorded action contains executable delegate data. Do not deserialize or invoke an untrusted action log.
- StreamLoger uses a lock on the supplied stream, so callers should not concurrently replace the static Stream while logging.
