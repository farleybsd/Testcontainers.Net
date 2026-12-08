using SSW.VerticalSliceArchitecture.Domain.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Heroes;

/// <summary>A hero, with the powers that add up to their power level.</summary>
/// <remarks>
/// The HTTP shape of the <see cref="Hero"/> aggregate. It lives at feature level, not in a slice:
/// every hero endpoint returns this one type. It is an allow-list — the entity itself is never
/// serialised, so its behaviour, domain events and audit "by" columns stay out of the contract.
/// </remarks>
public sealed record HeroResponse(
    Guid Id,
    string Name,
    string Alias,
    int PowerLevel,
    Guid? TeamId,
    IReadOnlyList<PowerResponse> Powers,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
{
    public static HeroResponse FromDomain(Hero hero)
    {
        ThrowIfNull(hero);

        return new HeroResponse(
            hero.Id.Value,
            hero.Name,
            hero.Alias,
            hero.PowerLevel,
            hero.TeamId?.Value,
            hero.Powers.Select(PowerResponse.FromDomain).ToList(),
            hero.CreatedAt,
            hero.UpdatedAt);
    }
}

/// <summary>One of a hero's powers.</summary>
public sealed record PowerResponse(string Name, int PowerLevel)
{
    public static PowerResponse FromDomain(Power power)
    {
        ThrowIfNull(power);

        return new PowerResponse(power.Name, power.PowerLevel);
    }
}
