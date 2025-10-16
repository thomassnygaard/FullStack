using FeedbackSystem.Modules.Feedback.Core.DAL.EF;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Feedback.Core.DAL
{

    internal static class Extensions
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            services.AddPostgres<FeedbackWriteDbContext>();
            services.AddPostgres<FeedbackReadDbContext>();
            services.AddScoped<IFeedbackRepository, FeedbackRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            return services;
        }
    }
}