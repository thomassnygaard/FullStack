using FeedbackSystem.Modules.Rating.Core.Domain.Exceptions;
using FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;
using FeedbackSystem.Shared.Abstractions.Domain;

namespace FeedbackSystem.Modules.Rating.Core.Domain.Entities;

public class StarEntity : AggregateRoot<Guid>
{
    public Guid Id { get; set; }
    public Guid ReferenceId { get; set; }
    private readonly LinkedList<StarItem> _starItems = new();

    
    public StarEntity(Guid referenceId)
    {
        ReferenceId = referenceId;
        Id = Guid.NewGuid();
        
    }

    public double AverageStars()
    {
        var totalStars = _starItems.Average(x => x.Value);
        return totalStars;
    }

    public double Stars(Guid userId)
    {
        var stars = _starItems.SingleOrDefault(x => x.UserId == userId);
        if (stars == null)
        {
            return 0;
        }
        return stars.Value;
    }
    
    private StarEntity()
    {
        
    }
    
    public void AddStarItem(StarItem item)
    {
        var exists = StarItemExists(item.UserId);
        if (exists)
        {
            var star = _starItems.SingleOrDefault(x => x.UserId == item.UserId);
            if (star != null)
            {
                if (item.Value is >= 1 and <= 5)
                {
                    _starItems.Remove(star);
                    star.Value = item.Value;
                    _starItems.AddLast(star);
                }
                else
                {
                    throw new InvalidStarValueException();
                }
            }
        }
        else
        {
            _starItems.AddLast(item);
        }
    }

    private bool StarItemExists(Guid userId)
    {
        return _starItems.Any(x => x.UserId == userId);
    }
}