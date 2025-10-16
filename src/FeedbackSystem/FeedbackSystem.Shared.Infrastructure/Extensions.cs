using System.Runtime.CompilerServices;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Api;
using FeedbackSystem.Shared.Infrastructure.Blob;
using FeedbackSystem.Shared.Infrastructure.DevOps;
using FeedbackSystem.Shared.Infrastructure.Exceptions;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using FeedbackSystem.Shared.Infrastructure.MessageBroker;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using FeedbackSystem.Shared.Infrastructure.User;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]
namespace FeedbackSystem.Shared.Infrastructure
{
    internal static class Extensions
    {
        /// <summary>
        /// Adds the infrastructure to the project. This includes cors, authentication, database, azure services configurations. 
        /// </summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // For allowing communication with frontend.
            services.AddCorsPolicy();
            
            services.AddHttpContextAccessor();
            services.AddControllers()
                .ConfigureApplicationPartManager(manager =>
                {
                    manager.FeatureProviders.Add(new InternalControllerFeatureProvider());
                });

            // Adds Jwt token authentication to application.
            services.AddJwtAuthentication();

            // Add user service.
            services.AddScoped<IUserContext, UserContext>();

            // Used for handling errors in modules.
            services.AddSingleton<ErrorHandlerMiddleware>();

            // Adds message brokers.
            services.AddMessageBrokers();
            
            // Add database.
            services.AddPostgres();

            // Add the api config from appsettings.json
            services.AddDevOpsOptions();
            
            // Add blob storage from azure (options)
            services.AddAzureBlobOptions();
            
            return services;
        }

        /// <summary>
        /// Uses the infrastructure. Adds cors, authentication, authorization and error handling middleware to project.
        /// </summary>
        public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder app)
        {
            app.UseCors("cors");
            app.UseJwtAuthentication();
            app.UseAuthorization();
            app.UseMiddleware<ErrorHandlerMiddleware>();
            return app;
        }

        /// <summary>
        /// Used to retrieve the options for example: cors policy, database, message broker, etc.
        /// Gathered from appsettings.json in API project.
        /// </summary>
        /// <returns>T</returns>  
        public static T GetOptions<T>(this IServiceCollection services, string sectionName) where T : new()
        {
            // Gets the service provider for the project.
            using var serviceProvider = services.BuildServiceProvider();
            
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            
            // Retrieves a section from appsettings.json.
            var section = configuration.GetSection(sectionName);
            var options = new T();
            section.Bind(options);

            return options;
        }
    }
}