namespace FeedbackSystem.Shared.Abstractions.CQRS.Queries;

public interface IQueryPaged : IQuery
{
    int Page { get; set; }
    int Count { get; set; }
}

public interface IQueryPaged<T> : IQueryPaged, IQuery<T>
{
    
}