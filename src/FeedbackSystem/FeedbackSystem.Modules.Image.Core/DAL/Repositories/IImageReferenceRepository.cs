using FeedbackSystem.Modules.Image.Core.Entities;

namespace FeedbackSystem.Modules.Image.Core.DAL.Repositories;

public interface IImageReferenceRepository
{
    Task<ImageReferenceEntity> GetAsync(Guid id);
    Task AddAsync(ImageReferenceEntity imageEntity);
    Task UpdateAsync(ImageReferenceEntity imageEntity);
    Task DeleteAsync(ImageReferenceEntity imageEntity);
    Task DeleteManyAsync(IEnumerable<ImageReferenceEntity> imageEntities);
}