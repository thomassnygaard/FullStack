using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FeedbackSystem.Shared.Abstractions.Jwt;
using Microsoft.IdentityModel.Tokens;


namespace FeedbackSystem.Shared.Infrastructure.Jwt;

public sealed class TokenManager : ITokenManager
{
    private readonly TokenOptions _options;
    private static readonly  Dictionary<string, IEnumerable<string>> EmptyClaims = new();
    private readonly string _issuer;
    private readonly SigningCredentials _signingCredentials;
    
    public TokenManager(TokenOptions options)
    {
        if (options?.IssuerSigningKey is null) throw new InvalidOperationException("Key is not set");

        _options = options;
        
        
        // Creating token
        var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.IssuerSigningKey));
        _signingCredentials = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);
        _issuer = options.Issuer;
    }
    
    public JwtToken CreateToken(string userId, string role = null!, string email = null!, string firstName = null!, string lastName = null!,IDictionary<string, IEnumerable<string>> claims = null!)
    {
        // User needs to have a ID to create a token.
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("User ID claim cannot be empty");
        }

        var now = DateTime.UtcNow;

        var jwtClaims = new List<Claim>()
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.UniqueName, userId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(now).ToUnixTimeMilliseconds().ToString())
        };

        // Claims about user.
        
        if (!string.IsNullOrWhiteSpace(role))
        {
            jwtClaims.Add(new Claim(ClaimTypes.Role, role));
        }
        
        if (!string.IsNullOrWhiteSpace(email))
        {
            jwtClaims.Add(new Claim(ClaimTypes.Email, email));
        }
        
        if (!string.IsNullOrWhiteSpace(firstName))
        {
            jwtClaims.Add(new Claim("FirstName", firstName));
        }
        
        if (!string.IsNullOrWhiteSpace(lastName))
        {
            jwtClaims.Add(new Claim("LastName", lastName));
        }
        
        if (claims?.Any() is true)
        {
            var customClaims = new List<Claim>();
            foreach (var (claim, values) in claims)
            {
                customClaims.AddRange(values.Select(value => new Claim(claim, value)));
            }

            jwtClaims.AddRange(customClaims);
        }

        // How long the token will last for.
        var expires = now.Add(_options.Expiry);

        // This function creates a new token.
        var jwt = new JwtSecurityToken(_issuer, claims: jwtClaims, notBefore: now, expires: expires,
            signingCredentials: _signingCredentials);

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);

        return new JwtToken()
        {
            AccessToken = token,
            RefreshToken = string.Empty,
            Expires = new DateTimeOffset(expires).ToUnixTimeMilliseconds(),
            Id = userId,
            Role = role ?? string.Empty,
            Email = email ?? string.Empty,
            FirstName = firstName,
            LastName = lastName,
            Claims = claims ?? EmptyClaims,
        };
    }
}