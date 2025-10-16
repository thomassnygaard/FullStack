using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;

public interface ICategoryRepository
{
    Task<CategoryType> GetAsync(Guid id);
    Task AddAsync(CategoryType categoryType);
    Task UpdateAsync(CategoryType categoryType);
    Task DeleteAsync(CategoryType categoryType);
}