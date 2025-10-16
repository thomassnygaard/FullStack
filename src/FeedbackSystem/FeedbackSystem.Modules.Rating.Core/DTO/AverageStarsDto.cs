namespace FeedbackSystem.Modules.Rating.Core.DTO;

public class AverageStarsDto
{
    public double AverageStars { get; set; }
    public double Stars { get; set; }

    public AverageStarsDto(double averageStars, double stars)
    {
        AverageStars = averageStars;
        Stars = stars;
    }
}