using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;

namespace FeedbackSystem.Shared.Infrastructure.Jwt
{

    internal sealed class DisabledAuthenticationPolicyEvaluator : PolicyEvaluator
    {
        public DisabledAuthenticationPolicyEvaluator(IAuthorizationService authorization) : base(authorization)
        {
        }

        public Task<AuthenticateResult> AuthenticateAsync(AuthorizationPolicy policy, HttpContext context)
        {
            var authenticationTicket = new AuthenticationTicket(new ClaimsPrincipal(),
                new AuthenticationProperties(), JwtBearerDefaults.AuthenticationScheme);
            return Task.FromResult(AuthenticateResult.Success(authenticationTicket));
        }

        public override Task<PolicyAuthorizationResult> AuthorizeAsync(AuthorizationPolicy policy,
            AuthenticateResult authenticateResult, HttpContext context, object resource)
        {
            return Task.FromResult(PolicyAuthorizationResult.Success());
        }
    }
}