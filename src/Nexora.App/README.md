# NEXORA WPF shell

A new UI shell that references Nexora.Core and Nexora.Windows. This is an early F0 integration, not a finished product.

Build on Windows with .NET 10 SDK:

```powershell
dotnet restore Nexora.Foundation.sln
dotnet build Nexora.Foundation.sln -c Release
dotnet test tests/Nexora.Core.Tests/Nexora.Core.Tests.csproj -c Release
```

The app currently provides a dark dashboard and a read-only WMI/system-drive scan. History, settings, localization, and persistent operation records are not yet implemented.
