# Legacy TCP service host

This project contains the service implementation used by the TcpService_ForTest solution. It includes Test.cs plus WebService client/server adapter source files.

The project is a .NET Framework 4.7 library and references a prebuilt Monsajem_incs_NetFramework assembly through a relative HintPath.

## Build

Open Tests/Network/TcpService_ForTest/TcpService/TcpService_test.csproj in Visual Studio on Windows with the .NET Framework 4.7 targeting pack installed. Ensure the referenced DLL exists at the HintPath configured in the project.

This is legacy integration-test code. It should not be treated as the current supported .NET 8 transport implementation without a migration and compatibility review.
