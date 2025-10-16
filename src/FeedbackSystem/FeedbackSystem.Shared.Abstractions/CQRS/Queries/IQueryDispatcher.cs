namespace FeedbackSystem.Shared.Abstractions.CQRS.Queries;

public interface IQueryDispatcher
{
    Task<T> QueryAsync<T>(IQuery<T> query);
}