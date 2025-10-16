using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
internal sealed class QueryDispatcher : IQueryDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public QueryDispatcher(IServiceProvider serviceProvider)
        => _serviceProvider = serviceProvider;
    
    // Used for automatic running of queries
    public async Task<T> QueryAsync<T>(IQuery<T> query)
    {
        using var scope = _serviceProvider.CreateScope();
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(T));
        var handler = scope.ServiceProvider.GetRequiredService(handlerType);

        return await (Task<T>) handlerType.GetMethod("HandleAsync")?
            .Invoke(handler, new[] {query});
    }
}