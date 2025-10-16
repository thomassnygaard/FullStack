using FeedbackSystem.Modules.Analytics.Core.DAL.EF.Context;
using FeedbackSystem.Modules.Analytics.Core.DAL.Repositories;
using FeedbackSystem.Modules.Analytics.Core.DTO;
using FeedbackSystem.Modules.Analytics.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Analytics.Core.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly DbSet<AnalyticsEntity> _analytics;

    public AnalyticsService(AnalyticsDbContext context)
    {
        _analytics = context.Analytics;
    }

    public async Task<int> GetFeedbackTraffic(DateTimeOffset from, DateTimeOffset to)
    {
        var utcFrom = from.ToUniversalTime();
        var utcTo = to.ToUniversalTime();
        
        var result = _analytics.Where(x => x.AtCreated >= utcFrom && x.AtCreated <= utcTo);
        
        
        var totalTraffic =  await result.CountAsync();
        return totalTraffic;
    }

    public async Task<double> GetAverageFeedbackProcessingTime(DateTimeOffset from, DateTimeOffset to)
    {
        
        var utcFrom = from.ToUniversalTime();
        var utcTo = to.ToUniversalTime();
        
        var totalCompleted = _analytics.Where(x => x.Completed == true);
        var sortByCreation = totalCompleted.Where(x => x.AtCreated >= utcFrom && x.AtCreated <= utcTo);
        var average = await sortByCreation.AverageAsync(x => (x.AtCompleted - x.AtCreated).TotalHours);

        return average;

    }

    public async Task<TotalFeedbacksByTypeDto> GetTotalFeedbacksByTypes(DateTimeOffset from, DateTimeOffset to)
    {
        var utcFrom = from.ToUniversalTime();
        var utcTo = to.ToUniversalTime();
        var result = _analytics.Where(x => x.AtCreated >= utcFrom && x.AtCreated <= utcTo);

        var totalFeedbackByTypes = new TotalFeedbacksByTypeDto
        {
            TotalGeneral = await result.CountAsync(x => x.Type.Contains( "General")),
            TotalFunctionalities = await result.CountAsync(x => x.Type.Contains("Functionality")),
            TotalIssues = await result.CountAsync(x => x.Type.Contains("Issue"))
        };

        return totalFeedbackByTypes;
    }
}