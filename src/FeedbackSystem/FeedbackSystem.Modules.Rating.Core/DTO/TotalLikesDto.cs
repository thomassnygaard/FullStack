namespace FeedbackSystem.Modules.Rating.Core.DTO;

public class TotalLikesDto
{
    public int TotalLikes { get; set; }
    public bool IsLiked { get; set; }

    public TotalLikesDto(int totalLikes, bool isLiked)
    {
        TotalLikes = totalLikes;
        IsLiked = isLiked;
    }
}