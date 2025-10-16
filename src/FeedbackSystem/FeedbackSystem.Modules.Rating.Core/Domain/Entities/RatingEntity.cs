using FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;
using FeedbackSystem.Shared.Abstractions.Domain;

namespace FeedbackSystem.Modules.Rating.Core.Domain.Entities;

public class RatingEntity : AggregateRoot<Guid>
{
    public Guid Id { get; set; }
    public Guid ReferenceId { get; set; }
    private readonly LinkedList<RatingItem> _ratingItems = new();

    public RatingEntity(Guid referenceId)
    {
        ReferenceId = referenceId;
        Id = Guid.NewGuid();
        
    }

    public bool IsLiked(Guid userId)
    {
        var liked = _ratingItems.SingleOrDefault(x => x.UserId == userId);
        if (liked is null)
        {
            return false;
        }
        return liked.Value;
    }
    public int TotalLikes()
    {
        var totalLikes = _ratingItems.Count(x => x.Value);
        return totalLikes;
    }
    private RatingEntity()
    {
        
    }
    
    public void AddRatingItem(RatingItem item)
    {
        var exists = RatingItemExists(item.UserId);
        if (exists)
        {
            var rating = _ratingItems.SingleOrDefault(x => x.UserId == item.UserId);
            if (rating != null)
            {
                _ratingItems.Remove(rating);
                rating.Value = !rating.Value;
                _ratingItems.AddLast(rating);
            }
        }
        else
        {
            _ratingItems.AddLast(item);
        }
    }

    public bool RatingItemExists(Guid userId)
    {
        return _ratingItems.Any(x => x.UserId == userId);
    }
}
