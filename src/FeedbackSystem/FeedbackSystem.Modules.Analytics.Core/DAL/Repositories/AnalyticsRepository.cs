using FeedbackSystem.Modules.Analytics.Core.DAL.EF.Context;
using FeedbackSystem.Modules.Analytics.Core.Entities;
using FeedbackSystem.Modules.Analytics.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Analytics.Core.DAL.Repositories;

public class AnalyticsRepository : IAnalyticsRepository
{
    private readonly AnalyticsDbContext _context;
    private readonly DbSet<AnalyticsEntity> _analytics;


    public AnalyticsRepository(AnalyticsDbContext context)
    {
        _context = context;
        _analytics = context.Analytics;
    }

    public async Task<AnalyticsEntity> GetAsync(Guid id)
    {
        var analytics = await _analytics.SingleOrDefaultAsync(x => x.Id == id);
        if (analytics != null)
        {
            return analytics;
        }
        else
        {
            throw new AnalytcisNotFoundException(id);
        }
    }

    public async Task AddAsync(AnalyticsEntity analyticsEntity)
    {
        await _analytics.AddAsync(analyticsEntity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(AnalyticsEntity analyticsEntity)
    {
        _analytics.Update(analyticsEntity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(AnalyticsEntity analyticsEntity)
    {
        _analytics.Remove(analyticsEntity);
        await _context.SaveChangesAsync();
    }
}