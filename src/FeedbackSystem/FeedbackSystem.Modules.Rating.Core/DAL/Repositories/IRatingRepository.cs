using FeedbackSystem.Modules.Rating.Core.Domain.Entities;

namespace FeedbackSystem.Modules.Rating.Core.DAL.Repositories;

public interface IRatingRepository
{
    Task<RatingEntity> GetAsync(Guid id);
    Task AddAsync(RatingEntity ratingEntity);
    Task UpdateAsync(RatingEntity ratingEntity);
    Task DeleteAsync(RatingEntity ratingEntity);
}