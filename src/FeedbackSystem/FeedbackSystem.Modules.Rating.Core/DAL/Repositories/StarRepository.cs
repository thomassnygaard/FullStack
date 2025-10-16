using FeedbackSystem.Modules.Rating.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Rating.Core.Domain.Entities;
using FeedbackSystem.Modules.Rating.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Rating.Core.DAL.Repositories;

public class StarRepository : IStarRepository
{
    
    private readonly RatingWriteDbContext _context;
    private readonly DbSet<StarEntity> _stars;

    public StarRepository( RatingWriteDbContext context)
    {
        _context = context;
        _stars = context.Stars;
    }
    
    public async Task<StarEntity> GetAsync(Guid id)
    {

        var rating = await _stars.Include("_starItems").SingleOrDefaultAsync(f => f.ReferenceId == id);

        if (rating is null)
        {
            throw new StarNotFoundException(id);
        }

        return rating;
        
    }

    public async Task AddAsync(StarEntity starEntity)
    {
        await _stars.AddAsync(starEntity); 
        await _context.SaveChangesAsync();    }

    public async Task UpdateAsync(StarEntity starEntity)
    {
        _stars.Update(starEntity);
        await _context.SaveChangesAsync();    }

    public async Task DeleteAsync(StarEntity starEntity)
    {
        _stars.Remove(starEntity);
        await _context.SaveChangesAsync();    }
}