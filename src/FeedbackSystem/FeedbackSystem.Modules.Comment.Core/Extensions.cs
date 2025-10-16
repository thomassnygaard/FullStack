using FeedbackSystem.Modules.Comment.Core.DAL;
using FeedbackSystem.Modules.Comment.Core.Domain.Factories;
using FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Comment.Core.Services;
using FeedbackSystem.Shared.Infrastructure.CQRS.Commands;
using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Comment.Core
{

    public static class Extensions
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            // Add messaging
            services.AddHostedService<MessagingBackgroundService>();

            // Add database schema
            services.AddDatabase();
            
            // For using command from CQRS pattern.
            services.AddCommands();

            // For using queries from CQRS pattern.
            services.AddQueries();
            
            // Adding the factories
            services.AddSingleton<ICommentFactory, CommentFactory>();
            return services;
        }

    }
}