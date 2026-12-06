# Installing StaadPro.Interop.Core

Use `StaadPro.Interop.Core` for modern .NET applications on Windows. The package ships a `net9.0-windows` library. Its package verification builds and runs on Windows .NET 9 and .NET 10. For .NET Framework 4.8.1 applications, use [StaadPro.Interop](https://github.com/StruXllence/StaadPro.Interop).

## Install a published preview

Target `net10.0-windows` for a new .NET 10 project, or `net9.0-windows` for an existing .NET 9 project. Substitute your project file in the command below.

.NET 10 SDK

~~~powershell
dotnet package add StaadPro.Interop.Core --project ./YourApp.csproj --prerelease --source https://api.nuget.org/v3/index.json
~~~

.NET 9 SDK

~~~powershell
dotnet add ./YourApp.csproj package StaadPro.Interop.Core --prerelease --source https://api.nuget.org/v3/index.json
~~~

In Visual Studio, choose the application project and enable **Include prerelease** in the NuGet Package Manager. To pin an exact version, copy it from the [published package list](https://www.nuget.org/packages/StaadPro.Interop.Core#versions-body-tab) and use `--version` in place of `--prerelease`.

## Read a running model

Install and license Bentley STAAD.Pro separately for live automation. Open a model and use a synchronous STA entry point in a console application. [Runnable C# example](https://github.com/StruXllence/StaadPro.Interop.Core#connect-to-staadpro-from-c). The wrapper's [acquisition guide](Wrapper-Foundation.md) explains selecting a specific model and resolving session errors.

## Build or verify locally

The repository uses the .NET 9.0.3xx SDK through `global.json`. To run the additional package verifier on .NET 10, install a .NET 10 SDK. Use a local NuGet feed and an exact version when installing a locally built archive. [Build and verification commands](Publishing.md).
