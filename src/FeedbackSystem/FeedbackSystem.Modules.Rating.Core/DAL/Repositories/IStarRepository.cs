using FeedbackSystem.Modules.Rating.Core.Domain.Entities;

namespace FeedbackSystem.Modules.Rating.Core.DAL.Repositories;

public interface IStarRepository
{
    
    Task<StarEntity> GetAsync(Guid id);
    Task AddAsync(StarEntity starEntity);
    Task UpdateAsync(StarEntity starEntity);
    Task DeleteAsync(StarEntity starEntity);
}