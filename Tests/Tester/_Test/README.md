# Tester timing executable

Run:

    dotnet run --project Tests/Tester/_Test/_Test.csproj -c Release

The current project targets net5.0.

The default program allocates a linked chain of one hundred million Item objects, then measures chain creation and traversal through Timing.run. This is intentionally a very large stress workload; lower the count before running on a machine with limited RAM.

The output timings are simple local measurements and are not directly comparable across different runtimes or hardware.
