using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using FeedbackSystem.Shared.Infrastructure.CQRS.Queries;
using FeedbackSystem.Shared.Infrastructure.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Feedback.Core.Queries.Handlers;

public class GetCategoriesHandler : IQueryHandler<GetCategories, Paged<CategoryDto>>
{
    private readonly DbSet<CategoryReadModel> _categories;

    public GetCategoriesHandler(FeedbackReadDbContext context)
    {
        _categories = context.Categories;
    }

    public Task<Paged<CategoryDto>> HandleAsync(GetCategories query)
    {
        var categories = _categories.AsQueryable();

        return categories.AsNoTracking()
            .Select(x => x.AsDto())
            .PaginateQueryAsync(query);
    }
}