# AGENTS.md

CNC (ЧПУ) machining calculator — Blazor WebAssembly PWA. All code, comments, XML docs, UI strings, and commit messages are in **Russian**; match that style.

## Stack & requirements

- **.NET 10** (`net10.0`) for every project. No `global.json` — needs the .NET 10 SDK.
- Windows + Visual Studio 2026 (VS 18) solution, but plain `dotnet` CLI works for build/test/publish.

## Projects

- `Sunduk.PWA/NCPilot.PWA.csproj` — the actual app. Blazor WASM PWA, `AssemblyName` is `NCPilot`. UI is MudBlazor **9.8.0** + CodeBeam MudBlazor.Extensions, Blazored.LocalStorage, BlazorDownloadFile, Blazor.Text.Editor, NCalcSync (calculator expressions).
- `Sunduk.Geometry/NCPilot.Geometry.csproj` — shared geometry library (tool-nose compensation, contour elements `Arc/Line/Point`). Referenced by PWA + both test projects.
- `Sunduk.Tests/NCPilot.Tests.csproj` — xUnit tests for the PWA CAM G-code generation (`Operation.RoughTurning` etc.).
- `Sunduk.Geometry.Tests/NCPilot.Geometry.Tests.csproj` — xUnit numeric tests for `ToolTipCompensation`.
- `Sunduk.WebApi/NCPilot.WebApi.csproj`, `Sunduk.DT.Api/NCPilot.DT.Api.csproj`, `Sunduk.Feedback/NCPilot.Feedback.csproj` — backend projects. `NCPilot.Feedback` uses MudBlazor **6.0.5** — do not "fix" the version mismatch with the PWA blindly.

The project files and namespaces use the NCPilot name. Existing source directories retain their Sunduk names.

## Commands

```sh
dotnet build NCPilot.sln
dotnet test                                   # runs both xUnit projects
dotnet run --project Sunduk.PWA/NCPilot.PWA.csproj
dotnet publish Sunduk.PWA/NCPilot.PWA.csproj -c Release --output release
```

Run a single test project: `dotnet test Sunduk.Geometry.Tests/NCPilot.Geometry.Tests.csproj`.

## Deployment & git

- Existing deployment workflows were removed from this repository. No production domains or deployment secrets are configured.
- `NCPilot.WebApi` reads SMTP credentials (`FeedbackFrom`/`FeedbackTo`/`FeedbackPass`) from user-secrets. Never hardcode or commit them.

## Persistence gotcha

`Sunduk.PWA/Infrastructure/State/MachineRegistry.cs` persists machines/tools in LocalStorage and applies **one-time migrations on load** (`MigrateXxx` methods). Any schema change to `Machine`/`Tool` (or its JSON shape) needs a matching migration or existing users silently lose/misload data. Migrations merge with seeds by `Id` rather than overwriting user edits.

## Tests

- xUnit (`[Fact]`), numeric asserts use 4-decimal precision (`Assert.Equal(expected, actual, 4)`).
- Some expected values in `ToolTipCompensationTests` are marked `CAD` — unverified and must be confirmed in CAD before trusting.
- `NCPilot.Tests` does structural G-code checks (cycle emitted, profile block present), not exact coordinate snapshots.
