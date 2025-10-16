using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Modules.Feedback.Core.Services;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.Queries.Handlers;

public class GetAllCategoriesHandler : IQueryHandler<GetAllCategories, IEnumerable<CategoryDto>>
{
    private readonly DbSet<CategoryReadModel> _categories;

    public GetAllCategoriesHandler(FeedbackReadDbContext context)
    {
        _categories = context.Categories;
    }
    

    public async Task<IEnumerable<CategoryDto>> HandleAsync(GetAllCategories query)
    {

        var categories = await _categories.ToListAsync();

        return categories
            .Select(x => x.AsDto())
            .AsEnumerable();
    }
}