# PROMAINTAIN - ASP.NET Core 2.1.526

This package is pinned for ASP.NET Core / .NET Core SDK 2.1.526 using `global.json`.

## Requirements

- .NET Core SDK 2.1.526
- ASP.NET Core 2.1 runtime
- Oracle Database 19c
- Oracle.EntityFrameworkCore 2.19.80

## Build

```powershell
dotnet restore
dotnet build
dotnet run
```

## Compatibility

- Target framework remains `netcoreapp2.1`.
- MVC uses ASP.NET Core 2.1-compatible `Startup`, `UseMvc`, and `IHostingEnvironment`.
- IIS hosting model is set to `OutOfProcess`, which is the correct safe setting for ASP.NET Core 2.1.
