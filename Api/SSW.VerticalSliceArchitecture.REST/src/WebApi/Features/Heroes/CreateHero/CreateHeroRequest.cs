namespace SSW.VerticalSliceArchitecture.Features.Heroes.CreateHero;

/// <summary>A new hero and their powers.</summary>
public sealed record CreateHeroRequest(
    string Name,
    string Alias,
    IReadOnlyList<CreateHeroPowerRequest> Powers);

/// <summary>One power, rated 1 to 10.</summary>
/// <remarks>
/// A power request per slice, rather than one shared type, keeps the slices independent. The cost is
/// a second structurally identical type in the contract; the benefit is that changing what
/// <c>CreateHero</c> accepts cannot change what <c>UpdateHero</c> accepts.
/// </remarks>
public sealed record CreateHeroPowerRequest(string Name, int PowerLevel);
