using FeedbackSystem.Modules.Feedback.Core.DAL;
using FeedbackSystem.Modules.Feedback.Core.Domain.Factories;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Infrastructure.CQRS.Commands;
using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Feedback.Core
{

    public static class Extensions 
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            // Add read service
            services.AddScoped<IFeedbackReadService, FeedbackReadService>();
            
            // For using command from CQRS pattern.
            services.AddCommands();
            
            // For using queries from CQRS pattern
            services.AddQueries();
            
            // Adding factory for creating feedbacks.
            services.AddSingleton<IFeedbackFactory, FeedbackFactory>();

            // Adds database schema.
            services.AddDatabase();
            
            // Adds ability to communicate with other modules decoupled.
            services.AddHostedService<MessagingBackgroundService>();

            return services;
        }
        
    }
}