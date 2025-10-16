using FeedbackSystem.Modules.Analytics.Core.Entities;

namespace FeedbackSystem.Modules.Analytics.Core.DAL.Repositories;

public interface IAnalyticsRepository
{
    Task<AnalyticsEntity> GetAsync(Guid id);
    Task AddAsync(AnalyticsEntity analyticsEntity);
    Task UpdateAsync(AnalyticsEntity analyticsEntity);
    Task DeleteAsync(AnalyticsEntity analyticsEntity);
}