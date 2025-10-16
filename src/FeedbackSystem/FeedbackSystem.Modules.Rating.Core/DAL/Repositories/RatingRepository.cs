using FeedbackSystem.Modules.Rating.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Rating.Core.Domain.Entities;
using FeedbackSystem.Modules.Rating.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Rating.Core.DAL.Repositories;

public class RatingRepository : IRatingRepository
{
    private readonly RatingWriteDbContext _context;
    private readonly DbSet<RatingEntity> _ratings;

    public RatingRepository( RatingWriteDbContext context)
    {
        _context = context;
        _ratings = context.Ratings;
    }
    
    public async Task<RatingEntity> GetAsync(Guid id)
    {

        var rating = await _ratings.Include("_ratingItems").SingleOrDefaultAsync(f => f.ReferenceId == id);

        if (rating is null)
        {
            throw new RatingNotFoundException(id);
        }

        return rating;
        
    }

    public async Task AddAsync(RatingEntity ratingEntity)
    {
        await _ratings.AddAsync(ratingEntity); 
        await _context.SaveChangesAsync();    }

    public async Task UpdateAsync(RatingEntity ratingEntity)
    {
        _ratings.Update(ratingEntity);
        await _context.SaveChangesAsync();    }

    public async Task DeleteAsync(RatingEntity ratingEntity)
    {
        _ratings.Remove(ratingEntity);
        await _context.SaveChangesAsync();    }
}