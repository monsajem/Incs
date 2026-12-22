# Legacy WebService test server

Contains WebService.cs, the server-side adapter for the TcpService_ForTest integration project.

The source is compiled into the parent TcpService_test project. Run the TestOnIt server executable from the solution to host the service, then connect the matching TestOnClient application.

Keep this legacy listener restricted to a local/trusted test environment unless authentication and transport security are added.
