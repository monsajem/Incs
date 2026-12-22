# DynamicAssembly test executable

Run:

    dotnet run --project Tests/DynamicAssembly/_Test/_Test.csproj

The console project targets net5.0 and references Monsajem_incs.

At present Program.Main is empty, so executing the project does not run an actual DynamicAssembly assertion. Add test methods and call them from Main before treating this folder as a regression suite.

A useful first test is to create a DynamicMethodBuilder delegate that adds one to an integer, invoke it with a known input, and assert the output. Add type-builder and field/method inspection tests afterward.
