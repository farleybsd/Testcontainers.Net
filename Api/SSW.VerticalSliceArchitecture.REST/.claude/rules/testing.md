---
paths:
  - "tests/**/*"
---

# Testing

`tests/WebApi.UnitTests/` — domain logic (entity invariants, value objects, factory rules), no
infrastructure. Reference: `tests/WebApi.UnitTests/Domain/Heroes/HeroTests.cs`.

Validators can be unit tested the same way — `new CreateHeroRequestValidator().Validate(request)` —
driving boundaries off the domain constants (`Hero.NameMaxLength`) rather than literals.

The GraphQL integration and architecture test projects were not ported to REST.

```bash
dotnet test
```
