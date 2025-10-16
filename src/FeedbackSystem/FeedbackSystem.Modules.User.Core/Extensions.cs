using FeedbackSystem.Modules.User.Core.DAL;
using FeedbackSystem.Modules.User.Core.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.User.Core
{
    public static class Extensions 
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddDatabase();
            
            return services;
        }
        
    }
}