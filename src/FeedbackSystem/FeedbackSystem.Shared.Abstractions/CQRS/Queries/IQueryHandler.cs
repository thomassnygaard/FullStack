namespace FeedbackSystem.Shared.Abstractions.CQRS.Queries;

public interface IQueryHandler<in TQuery, T> where TQuery : class, IQuery<T>
{
    Task<T> HandleAsync(TQuery query);
}