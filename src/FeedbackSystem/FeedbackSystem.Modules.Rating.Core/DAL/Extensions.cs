using FeedbackSystem.Modules.Rating.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Rating.Core.DAL;

internal static  class Extensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddPostgres<RatingWriteDbContext>();
        services.AddPostgres<RatingReadDbContext>();
        services.AddScoped<IRatingRepository, RatingRepository>();
        services.AddScoped<IStarRepository, StarRepository>();
        return services;
    }
}