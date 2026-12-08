using SSW.VerticalSliceArchitecture.Common.Http;
using SSW.VerticalSliceArchitecture.Domain.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.GetAllHeroes;

public class GetAllHeroesRequestValidator : AbstractValidator<GetAllHeroesRequest>
{
    public GetAllHeroesRequestValidator()
    {
        Include(new PagedRequestValidator());

        RuleFor(v => v.Name)
            .MaximumLength(Hero.NameMaxLength);

        RuleFor(v => v.Alias)
            .MaximumLength(Hero.AliasMaxLength);

        RuleFor(v => v.MinPowerLevel)
            .GreaterThanOrEqualTo(0);

        RuleFor(v => v.MaxPowerLevel)
            .GreaterThanOrEqualTo(v => v.MinPowerLevel ?? 0);

        RuleFor(v => v.SortBy)
            .IsInEnum();
    }
}
