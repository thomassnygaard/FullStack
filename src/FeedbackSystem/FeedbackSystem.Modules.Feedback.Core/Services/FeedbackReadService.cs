using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.Services;

public class FeedbackReadService : IFeedbackReadService
{
    private readonly FeedbackReadDbContext _context;

    public FeedbackReadService(FeedbackReadDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CategoryExistsAsync(string category)
    {
        return await _context.Categories.AnyAsync(x => x.Value == category);
    }

    public Task<bool> ExistsByTitleAsync(string title)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}