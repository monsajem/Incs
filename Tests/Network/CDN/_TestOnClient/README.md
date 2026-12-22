# CDN console test wrapper

The _TestOnClient project is a small console entry point that sets the console title and calls DB_Test.Test().

## Run

Open the CDN solution and choose _TestOnClient as the startup project, or build/run its project from Visual Studio. This is a legacy project; inspect its csproj for the target framework and required references.

The actual test behavior is in Client_DB.cs. Review that file for endpoint configuration and the expected server-side test data before execution.
