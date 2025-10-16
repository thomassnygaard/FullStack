using FeedbackSystem.Modules.Rating.Core.Domain.Entities;

namespace FeedbackSystem.Modules.Rating.Core.Domain.Factories;

public interface IRatingFactory
{
    RatingEntity CreateRatingEntity(Guid referenceId);
    StarEntity CreateStarEntity(Guid referenceId);
}