using FeedbackSystem.Modules.Analytics.Core.DTO;

namespace FeedbackSystem.Modules.Analytics.Core.Services;

public interface IAnalyticsService
{
    Task<int> GetFeedbackTraffic(DateTimeOffset from, DateTimeOffset to);

    Task<double> GetAverageFeedbackProcessingTime(DateTimeOffset from, DateTimeOffset to);

    Task<TotalFeedbacksByTypeDto> GetTotalFeedbacksByTypes(DateTimeOffset from, DateTimeOffset to);
}