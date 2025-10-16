using FeedbackSystem.Modules.Rating.Core.Domain.Entities;

namespace FeedbackSystem.Modules.Rating.Core.Domain.Factories;

public class RatingFactory: IRatingFactory
{
    public RatingEntity CreateRatingEntity(Guid referenceId)
        => new(referenceId);

    public StarEntity CreateStarEntity(Guid referenceId)
        => new(referenceId);
}