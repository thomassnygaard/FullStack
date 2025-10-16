using System.Text;
using FeedbackSystem.Shared.Abstractions.Jwt;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.IdentityModel.Tokens;

namespace FeedbackSystem.Shared.Infrastructure.Jwt
{
    public static class Extensions
    {
        private const string AccessTokenCookieName = "__access-token";
        private const string AuthorizationHeader = "authorization";

        /// <summary>
        /// Adds JWT Authentication to the project.
        /// </summary>
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services,
            Action<JwtBearerOptions> optionsFactory = null!)
        {
            var options = services.GetOptions<TokenOptions>("jwt");
            services.AddSingleton<ITokenManager, TokenManager>();

            if (options.AuthenticationDisabled)
                services.AddSingleton<IPolicyEvaluator, DisabledAuthenticationPolicyEvaluator>();
            
            var tokenValidationParameters = new TokenValidationParameters
            {
                ClockSkew = TimeSpan.Zero,
                RequireAudience = options.RequireAudience,
                RequireExpirationTime = options.RequireExpirationTime,
                RequireSignedTokens = options.RequireSignedTokens,
                SaveSigninToken = options.SaveSigninToken,
                ValidateActor = options.ValidateActor,
                ValidateAudience = options.ValidateAudience,
                ValidateIssuer = options.ValidateIssuer,
                ValidateIssuerSigningKey = options.ValidateIssuerSigningKey,
                ValidateLifetime = options.ValidateLifetime,
                ValidateTokenReplay = options.ValidateTokenReplay,
                ValidAudience = options.ValidAudience,
                ValidAudiences = options.ValidAudiences,
                ValidIssuer = options.ValidIssuer,
                ValidIssuers = options.ValidIssuers
            };
            if (string.IsNullOrWhiteSpace(options.IssuerSigningKey))
                throw new ArgumentException("Missing issuer signing key.", nameof(options.IssuerSigningKey));

            var rawKey = Encoding.UTF8.GetBytes(options.IssuerSigningKey);
            tokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(rawKey);

            if (!string.IsNullOrWhiteSpace(options.AuthenticationType))
                tokenValidationParameters.AuthenticationType = options.AuthenticationType;

            if (!string.IsNullOrWhiteSpace(options.NameClaimType))
                tokenValidationParameters.NameClaimType = options.NameClaimType;

            if (!string.IsNullOrWhiteSpace(options.RoleClaimType))
                tokenValidationParameters.RoleClaimType = options.RoleClaimType;


            services.AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                o.Authority = options.Authority;
                o.Audience = options.Audience;
                o.MetadataAddress = options.MetadataAddress;
                o.SaveToken = options.SaveToken;
                o.RefreshOnIssuerKeyNotFound = options.RefreshOnIssuerKeyNotFound;
                o.RequireHttpsMetadata = options.RequireHttpsMetadata;
                o.IncludeErrorDetails = options.IncludeErrorDetails;
                o.TokenValidationParameters = tokenValidationParameters;
                if (!string.IsNullOrWhiteSpace(options.Challenge))
                    o.Challenge = options.Challenge;

                o.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (context.Request.Cookies.TryGetValue(AccessTokenCookieName, out var token))
                        {
                            context.Token = token;
                        }

                        return Task.CompletedTask;
                    }
                };
                
                optionsFactory?.Invoke(o);
            });

            services.AddSingleton(options);
            services.AddSingleton(tokenValidationParameters);

            services.AddAuthorization();

            return services;
        }
        
        public static IApplicationBuilder UseJwtAuthentication(this IApplicationBuilder app)
        {
            app.UseAuthentication();
            app.Use(async (ctx, next) =>
            {
                if (ctx.Request.Headers.ContainsKey(AuthorizationHeader))
                {
                    ctx.Request.Headers.Remove(AuthorizationHeader);
                }

                if (ctx.Request.Cookies.ContainsKey(AccessTokenCookieName))
                {
                    var authenticateResult = await ctx.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);
                    if (authenticateResult.Succeeded && authenticateResult.Principal is not null)
                    {
                        ctx.User = authenticateResult.Principal;
                    }
                }
                
                await next();
            });

            return app;
        }
    }
}