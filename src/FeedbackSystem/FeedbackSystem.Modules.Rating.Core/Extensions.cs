using FeedbackSystem.Modules.Rating.Core.DAL;
using FeedbackSystem.Modules.Rating.Core.Domain.Factories;
using FeedbackSystem.Modules.Rating.Core.Services;
using FeedbackSystem.Shared.Infrastructure.CQRS.Commands;
using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Rating.Core
{

    public static class Extensions
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddScoped<IRatingFactory, RatingFactory>();
            services.AddHostedService<MessagingBackgroundService>();
            services.AddDatabase();
            services.AddCommands();
            services.AddQueries();

            return services;
        }

    }
}