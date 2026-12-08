namespace SSW.VerticalSliceArchitecture.Common.Http;

/// <summary>Defaults and limits shared by every list endpoint.</summary>
public static class Paging
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 10;

    /// <remarks>Asking for more than this is a 400, not a clamp: a silently shorter page looks like the end of the data.</remarks>
    public const int MaxPageSize = 50;

    /// <summary>Counts, then reads one page of an already filtered and ordered query.</summary>
    public static async Task<PagedResponse<TResponse>> ToPagedResponseAsync<TEntity, TResponse>(
        this IQueryable<TEntity> query,
        IPagedRequest request,
        Func<TEntity, TResponse> map,
        CancellationToken cancellationToken)
    {
        ThrowIfNull(request);
        ThrowIfNull(map);

        var page = request.Page ?? DefaultPage;
        var pageSize = request.PageSize ?? DefaultPageSize;

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<TResponse>(items.Select(map).ToList(), page, pageSize, totalCount);
    }
}

public enum SortDirection
{
    Asc = 1,
    Desc = 2
}

/// <summary>The query-string arguments every list request shares.</summary>
public interface IPagedRequest
{
    /// <summary>1-based page number. Defaults to 1.</summary>
    int? Page { get; }

    /// <summary>Items per page, 1 to 50. Defaults to 10.</summary>
    int? PageSize { get; }

    /// <summary>Defaults to <see cref="Http.SortDirection.Asc"/>.</summary>
    SortDirection? SortDirection { get; }
}

/// <summary>
/// The paging rules every list request shares. A list request's own validator pulls these in with
/// <c>Include(new PagedRequestValidator())</c>.
/// </summary>
public sealed class PagedRequestValidator : AbstractValidator<IPagedRequest>
{
    public PagedRequestValidator()
    {
        RuleFor(r => r.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(r => r.PageSize)
            .InclusiveBetween(1, Paging.MaxPageSize);

        RuleFor(r => r.SortDirection)
            .IsInEnum();
    }
}

/// <summary>One page of a list, with what a client needs to ask for the next one.</summary>
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPreviousPage => Page > 1;

    public bool HasNextPage => Page < TotalPages;
}
