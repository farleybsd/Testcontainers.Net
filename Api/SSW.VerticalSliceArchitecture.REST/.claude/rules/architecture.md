---
paths:
  - "src/WebApi/Features/**/*"
  - "src/WebApi/Common/Http/**/*"
  - "src/WebApi/Common/Interfaces/**/*"
  - "src/WebApi/Host/**/*"
---

# Architecture — Vertical Slices + REST (Minimal APIs)

## Project layout

```
src/Domain/                 # the model, with no framework dependencies
src/WebApi/                 # the endpoints, the slices, and persistence
src/ServiceDefaults/        # Aspire telemetry, health checks, service discovery
```

The Domain project references Ardalis.Specification, ErrorOr and Vogen only. EF Core and ASP.NET
Core stay out: the model must not learn how it is stored or served.

## Slice layout

```
src/WebApi/Features/{Feature}/
  {Feature}Feature.cs        # IFeature: route prefix, Swagger tag, Group(app), feature DI
  {Aggregate}Response.cs     # the HTTP shape of the aggregate — shared by every slice
  {UseCase}/                 # one folder per use case
    {UseCase}Endpoint.cs     # IEndpoint: MapEndpoint + static HandleAsync
    {UseCase}Request.cs      # body or [AsParameters] query record, when the endpoint takes one
    {UseCase}RequestValidator.cs
```

Reference slices: `Heroes/CreateHero/` (command with a body), `Heroes/GetAllHeroes/` (list with
filter/sort/paging), `Teams/GetTeam/` (single item), `Teams/ExecuteMission/` (domain `ErrorOr` →
409), `Heroes/PowerLevelUpdated/` (server-sent events plus a domain event handler).

## Conventions

- Namespace mirrors the folder: `Features.Heroes.CreateHero`.
- One endpoint class per slice, `sealed class {UseCase}Endpoint : IEndpoint`. `MapEndpoint` maps
  exactly one route through `{Feature}Feature.Group(app)`; `EndpointDiscovery` finds it — there is
  no central route table.
- Every route gets `.WithName("{UseCase}")` and `.WithSummary(...)`; those are what Swagger shows.
- Handlers return typed `Results<...>` (`Ok<T>`, `Created<T>`, `ValidationProblem`,
  `ProblemHttpResult`). The typed union is the Swagger response list. `ProblemHttpResult` carries no
  status of its own, so declare each with `.ProducesProblem(StatusCodes.Status404NotFound)`.
- **IDs cross the HTTP boundary as `Guid`** with a `:guid` route constraint, and become strongly
  typed at the edge: `HeroId.From(heroId)`. Responses expose `Guid`, never the Vogen struct.
- The id of the resource lives in the route, not in the body.
- Services in the handler signature (`ApplicationDbContext`, `IValidator<T>`) are resolved per request.
- A slice never references another slice. Shared shapes (`HeroResponse`, `TeamResponse`) and the
  route group live at feature level.

## Responses

Never serialise an entity. A `{Aggregate}Response` record at feature level is the allow-list of
what the API publishes, built with a static `FromDomain`. Aggregates loaded for a response that
includes navigation collections must be loaded with their Ardalis spec (`TeamSpec.ById`), or the
lists come back silently empty.

## Paging, filtering and sorting

- The list request is an `[AsParameters]` record implementing `IPagedRequest`; its validator calls
  `Include(new PagedRequestValidator())`.
- Defaults and limits in `Common/Http/Paging.cs`: page 1, 10 per page, 50 maximum. Asking for more
  than the maximum is a **400**, not a clamp.
- Filters are explicit nullable query parameters — the allow-list. Text filters are "contains" via
  `EF.Functions.Like(..., LikePattern.Contains(value), LikePattern.EscapeCharacter)`.
- Sort fields are a per-slice enum (`HeroSortBy`), so an unknown field fails binding with 400 and
  Swagger shows a dropdown. The id is always the last sort key, for stable pages.
- Filter, then sort, then page (`ToPagedResponseAsync`), returning `PagedResponse<T>`.

## Errors

All errors are RFC 9457 problem details.

- Validation is FluentValidation, called explicitly as the first thing the handler does:
  `var validation = await validator.ValidateAsync(request, ct); if (!validation.IsValid) return validation.ToValidationProblem();` → **400**.
- The domain returns `ErrorOr`. The slice turns it into HTTP with `error.ToProblem()` /
  `result.ToProblem()`: `NotFound` → **404**, `Conflict` → **409**, with the error code in the `code`
  extension. An unmapped `ErrorType` throws, so a missing mapping is loud.
- A failure inside a domain event handler throws `EventualConsistencyException`.
- Anything else is a 500 problem response from `UseExceptionHandler`.

## Domain events

An aggregate raises an `IDomainEvent` with `AddDomainEvent`; `DispatchDomainEventsInterceptor`
collects them after `SaveChanges`, and `EventualConsistencyMiddleware` publishes them once the
response is written. A handler implements `IDomainEventHandler<TEvent>` and lives in the slice that
*reacts*. `PowerLevelUpdatedEvent` has a Teams handler (recalculates the team total) and a Heroes
handler (pushes the hero to the SSE stream). Each handler runs in its own DI scope.

## Gotchas

- An endpoint class that does not implement `IEndpoint` is never mapped, silently.
- A `ProblemHttpResult` without `.ProducesProblem(...)` is missing from Swagger.
- Loading an aggregate without its Ardalis spec returns silently incomplete data.
- `HeroPowerLevelUpdates` is in-memory: one process only. Swap for a broker before scaling out.
