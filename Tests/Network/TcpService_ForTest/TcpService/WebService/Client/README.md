# Legacy WebService test client

Contains ClientWebService.cs, the client-side adapter used by the TcpService_ForTest legacy test solution.

The code is compiled as part of TcpService_test.csproj; it is not a standalone application. Build the parent project in Visual Studio with its .NET Framework 4.7 references configured.

Review the endpoint and message protocol in the source before connecting it to a server. This adapter is test infrastructure, not an independently versioned public client API.
