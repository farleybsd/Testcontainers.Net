namespace SSW.VerticalSliceArchitecture.Features.Heroes.UpdateHero;

/// <summary>The hero's new name, alias and powers. The powers replace the old ones entirely.</summary>
/// <remarks>The hero's id is in the route, not the body: the URL names the resource being replaced.</remarks>
public sealed record UpdateHeroRequest(
    string Name,
    string Alias,
    IReadOnlyList<UpdateHeroPowerRequest> Powers);

/// <summary>One power, rated 1 to 10.</summary>
public sealed record UpdateHeroPowerRequest(string Name, int PowerLevel);
