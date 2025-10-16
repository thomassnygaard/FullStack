using FeedbackSystem.Modules.Feedback.Core.DAL.EF;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

// This class will have simple CRUD operations. Check commands and queries folder for more complex operations.
namespace FeedbackSystem.Modules.Feedback.Core.DAL.Repositories
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly FeedbackWriteDbContext _context;
        private readonly DbSet<FeedbackEntity> _feedbacks;

        public FeedbackRepository( FeedbackWriteDbContext context)
        {
            _context = context;
            _feedbacks = context.Feedbacks;
        }

        public async Task<FeedbackEntity> GetAsync(FeedbackId id)
        {
            var feedback = await _feedbacks.Include("_updateItems").SingleOrDefaultAsync(f => f.Id == id);

            if (feedback is null)
            {
                throw new FeedbackNotFoundException(id);
            }

            return feedback;
        }

        public async Task AddAsync(FeedbackEntity feedbackEntity)
        {
            await _feedbacks.AddAsync(feedbackEntity); 
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(FeedbackEntity feedbackEntity)
        {
            _feedbacks.Update(feedbackEntity);
             await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(FeedbackEntity feedbackEntity)
        {
            _feedbacks.Remove(feedbackEntity);
            await _context.SaveChangesAsync();
        }
    }
}