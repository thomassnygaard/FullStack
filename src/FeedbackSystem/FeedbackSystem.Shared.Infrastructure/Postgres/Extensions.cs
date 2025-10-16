using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Shared.Infrastructure.Postgres
{

    public static class Extensions
    {
        /// <summary>
        /// Used for adding PostgreSQL to the prosject. PostgreSQL options is defined in appsettings.json.
        /// </summary>
        internal static IServiceCollection AddPostgres(this IServiceCollection services)
        {
            var options = services.GetOptions<PostgresOptions>("postgres");
            services.AddSingleton(options);

            return services;
        }

        /// <summary>
        /// Adds DBContexts in the project's PostgreSQL database.
        /// </summary>
        public static IServiceCollection AddPostgres<T>(this IServiceCollection services) where T : DbContext
        {
            var options = services.GetOptions<PostgresOptions>("postgres");

            // Adds db context to PostgreSQL
            services.AddDbContext<T>(x => x.UseNpgsql(options.ConnectionString));

            using var scope = services.BuildServiceProvider().CreateScope();
            
            var dbContext = scope.ServiceProvider.GetRequiredService<T>();
            
            dbContext.Database.Migrate();

            return services;
        }
        
        
    }
}