using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Shared.Abstractions.Pagination;

public class Paged<T> : PagedTemplate
{ 
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    public bool Empty => Items is null || !Items.Any();

    public Paged()
    {
        CurrentPage = 1;
        TotalCount = 1;
        CountPerPage = 10;
    }

    public Paged(IReadOnlyList<T> items,
        int currentPage, int countPerPage,
        int totalPages, int totalCount) :
        base(currentPage, countPerPage, totalPages, totalCount)
    {
        Items = items;
    }

    public static Paged<T> Create(IReadOnlyList<T> items,
        int currentPage, int countPerPage,
        int totalPages, int totalCount)
        => new(items, currentPage, countPerPage, totalPages, totalCount);

    public static Paged<T> From(PagedTemplate result, IReadOnlyList<T> items)
        => new(items, result.CurrentPage, result.CountPerPage, result.TotalPages, result.TotalCount);

    public static Paged<T> AsEmpty => new();

    public Paged<TResult> Map<TResult>(Func<T, TResult> map)
        => Paged<TResult>.From(this, Items.Select(map).ToList());
}