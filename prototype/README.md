# NEXORA prototype

This folder contains the initial WPF proof of concept that was created before the production architecture was finalized.

## Included

- Dark WPF dashboard
- Basic Windows, CPU, GPU, RAM, and system-drive diagnostics
- Conservative cleanup of the current user's temporary directory
- Optional DISM RestoreHealth and SFC scan, with user confirmation and UAC elevation

## Requirements

- Windows 11
- .NET 10 SDK
- Visual Studio 2022 with the .NET desktop development workload, or the .NET CLI

## Build

From this directory:

```powershell
dotnet restore .\Nexora\Nexora.csproj
dotnet build .\Nexora\Nexora.csproj -c Release
dotnet run --project .\Nexora\Nexora.csproj
```

## Important status and limitations

This is an early prototype, not a finished optimizer. The UI and several operations are proof-of-concept implementations. It has not been validated by a Windows build/test run in this repository yet.

Before production use, review the cleanup behavior, error handling, process cancellation, localization, operation logging, and elevated-operation architecture. Hardware diagnostics depend on WMI availability. Windows repair commands can take a long time and must be tested on supported Windows 11 configurations.
