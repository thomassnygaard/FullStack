namespace FeedbackSystem.Shared.Infrastructure.Api;

public class CorsOptions
{
    public bool AllowCredentials { get; set; }
    public IEnumerable<string> AllowedOrigins { get; set; } = null!;
    public IEnumerable<string> AllowedMethods { get; set; } = null!;
    public IEnumerable<string> AllowedHeaders { get; set; } = null!;
    public IEnumerable<string> ExposedHeaders { get; set; } = null!;
}