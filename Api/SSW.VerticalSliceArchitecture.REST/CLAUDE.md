# SSW Vertical Slice Architecture (REST) — Agent Instructions

## Project Overview

**.NET 10 + Vertical Slice Architecture + REST (Minimal APIs) + Swagger + Aspire + SQL Server.**
A REST rewrite of the GraphQL template: same domain, same rules, same slice-per-folder design.
Each use case is a self-contained vertical slice in its own folder under
`src/WebApi/Features/{Feature}/{UseCase}/`, contributing one HTTP endpoint. The domain is a separate
project, `src/Domain`, with no framework dependencies; infrastructure (EF Core, middleware,
services, HTTP helpers) lives in `src/WebApi/Common/`. Terms are defined in `CONTEXT.md`.

## Technology Stack

- **.NET 10**, ASP.NET Core **Minimal APIs**, EF Core (**SQL Server**)
- **Swashbuckle** — OpenAPI document + Swagger UI at `/swagger`
- **Aspire** — local orchestration, observability, service discovery
- **Vogen** — strongly typed IDs
- **Ardalis.Specification** — query specs
- **ErrorOr** + **FluentValidation** — result & input handling, surfaced as RFC 9457 problem details
- **Bogus** — dev seed data
- **xUnit** — domain unit tests

## Rules

| File | Covers |
|---|---|
| `.claude/rules/architecture.md` | slice layout, endpoints, responses, paging/filter/sort, errors, domain events |
| `.claude/rules/domain.md` | entities, aggregates, value objects, specs, strongly typed IDs, domain events |
| `.claude/rules/database.md` | adding entities, migration commands, seeding |
| `.claude/rules/dependencies.md` | NuGet audit (NU1903) failures, transitive pinning |
| `.claude/rules/verification.md` | what "done" means |

## Endpoints

| Method | Route | Slice |
|---|---|---|
| POST | `/api/heroes` | `Heroes/CreateHero` |
| GET | `/api/heroes` | `Heroes/GetAllHeroes` (filter, sort, page) |
| GET | `/api/heroes/{heroId}` | `Heroes/GetHero` |
| PUT | `/api/heroes/{heroId}` | `Heroes/UpdateHero` |
| GET | `/api/heroes/power-level-updates` | `Heroes/PowerLevelUpdated` (server-sent events) |
| POST | `/api/teams` | `Teams/CreateTeam` |
| GET | `/api/teams` | `Teams/GetAllTeams` (filter, sort, page) |
| GET | `/api/teams/{teamId}` | `Teams/GetTeam` |
| POST | `/api/teams/{teamId}/heroes/{heroId}` | `Teams/AddHeroToTeam` |
| POST | `/api/teams/{teamId}/missions` | `Teams/ExecuteMission` |
| POST | `/api/teams/{teamId}/missions/current/complete` | `Teams/CompleteMission` |

## Running the App

```bash
dotnet tool restore   # first run only — the migrations resource needs dotnet-ef
aspire start
```

Aspire provisions SQL Server (Docker/Podman), applies migrations through its `migrations` resource,
seeds dev data via `tools/Seeder`, then exposes the API at `https://localhost:7255` with Swagger UI
at `https://localhost:7255/swagger`.

Without Aspire, point `ConnectionStrings:AppDb` at a SQL Server, run
`dotnet ef database update --project src/WebApi`, then `dotnet run --project src/WebApi`.

## Reference Slice

`src/WebApi/Features/Heroes/CreateHero/` is the canonical example. Copy its shape when adding a use case.

## Not Included (by design)

- **Auth** — add the auth scheme your project needs.
- **Per-feature DI** — most slices don't need `IFeature.ConfigureServices()`.
