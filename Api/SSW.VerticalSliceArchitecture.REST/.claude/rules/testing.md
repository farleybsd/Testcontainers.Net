---
paths:
  - "tests/**/*"
---

# Testing

`tests/WebApi.UnitTests/` — domain logic (entity invariants, value objects, factory rules), no
infrastructure. Reference: `tests/WebApi.UnitTests/Domain/Heroes/HeroTests.cs`.

Validators can be unit tested the same way — `new CreateHeroRequestValidator().Validate(request)` —
driving boundaries off the domain constants (`Hero.NameMaxLength`) rather than literals.

`tests/WebApi.IntegrationTests/` — endpoints over HTTP against a real SQL Server (Testcontainers,
needs Docker). Follows the `WebApplicationFactory` approach of
<https://dotnet.testcontainers.org/examples/aspnet/>:

- `MsSqlFixture` (`IClassFixture`) starts the container, builds one `CustomWebApplicationFactory`,
  applies migrations once and creates a Respawn checkpoint. The image is pinned in the fixture.
- `CustomWebApplicationFactory` overrides the connection string with `UseSetting`, so the app's
  interceptors and retry policy stay registered.
- Tests call `fixture.ResetDatabaseAsync()` in `InitializeAsync` and
  `fixture.Factory.WaitForPendingRequestsAsync()` in `DisposeAsync` (domain events publish after the response).

Reference: `tests/WebApi.IntegrationTests/Features/Hero/CreateHero/CreateHeroEndpointTest.cs`.

To run the integration tests inside a container instead (same environment locally and in CI; the
Docker socket is mounted so Testcontainers starts SQL Server as a sibling container):

```bash
docker compose -f docker-compose.tests.yml up --build --abort-on-container-exit --exit-code-from integration-tests
```

On Docker Engine for Linux, set `TESTCONTAINERS_HOST_OVERRIDE=` (empty); the default `host.docker.internal`
is for Docker Desktop.

The GraphQL architecture test project was not ported to REST.

```bash
dotnet test
```
