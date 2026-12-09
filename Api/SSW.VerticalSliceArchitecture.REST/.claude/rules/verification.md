---
paths:
  - "**/*"
---

# Verification

1. **Build both configurations** — `dotnet build` and `dotnet build -c Release`. Release treats
   warnings (including NuGet audit `NU1902`/`NU1903`) as errors. See [dependencies.md](dependencies.md).
2. **Tests** — `dotnet test` (domain unit tests and integration tests; the latter need Docker running).
3. **Migrations in step with the model** —
   `dotnet ef migrations has-pending-model-changes --project src/WebApi --startup-project src/WebApi`.
4. **Boot under Aspire** — `aspire start`; SQL Server, `migrations`, `seeder` and `api` must all
   reach a healthy/finished state.
5. **Smoke-test over HTTP** — Swagger UI at `https://localhost:7255/swagger`, or:

```bash
curl -sk https://localhost:7255/api/heroes?pageSize=5
curl -sk https://localhost:7255/api/heroes?pageSize=51          # 400: over the maximum
curl -sk -X POST https://localhost:7255/api/teams -H 'content-type: application/json' -d '{"name":""}'  # 400
curl -skN https://localhost:7255/api/heroes/power-level-updates  # SSE stream; PUT a hero in another shell
```

Check the status code **and** the problem-details body on the failure paths.
