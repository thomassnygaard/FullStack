using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly FeedbackWriteDbContext _context;
    private readonly DbSet<CategoryType> _categories;

    public CategoryRepository(FeedbackWriteDbContext context)
    {
        _context = context;
        _categories = context.Categories;
    }

    public async Task<CategoryType> GetAsync(Guid id)
    {
        var category = await _categories.SingleOrDefaultAsync(x => x.Id == id);

        if (category is null)
        {
            return null;
        }

        return category;
    }

    public async Task AddAsync(CategoryType categoryType)
    {
        await _categories.AddAsync(categoryType);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CategoryType categoryType)
    {
        _categories.Update(categoryType);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(CategoryType categoryType)
    {
        _categories.Remove(categoryType);
        await _context.SaveChangesAsync();
    }
}