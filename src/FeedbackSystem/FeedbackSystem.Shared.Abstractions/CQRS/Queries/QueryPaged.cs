using FeedbackSystem.Shared.Abstractions.Pagination;

namespace FeedbackSystem.Shared.Abstractions.CQRS.Queries;

public abstract class QueryPaged : IQueryPaged
{
    public int Page { get; set; }
    public int Count { get; set; }
}

public abstract class QueryPaged<T> : QueryPaged, IQueryPaged<Paged<T>>
{
    
}