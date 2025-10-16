namespace FeedbackSystem.Shared.Abstractions.Jwt
{

    public interface ITokenManager
    {
        JwtToken CreateToken(string userId, string role = null!, string email = null!, string firstName = null!,
            string lastName = null!, IDictionary<string, IEnumerable<string>> claims = null!);
    }
}