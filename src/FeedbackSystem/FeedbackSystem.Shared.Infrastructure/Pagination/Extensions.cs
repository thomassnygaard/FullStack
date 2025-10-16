using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Shared.Infrastructure.Pagination;

public static class Extensions
{
    public static Task<Paged<T>> PaginateQueryAsync<T>(this IQueryable<T> data, IQueryPaged query)
        => data.PaginateQueryAsync(query.Page, query.Count);

    /// <summary>
    /// Used for async pagination of a queryable.
    /// </summary>
    public static async Task<Paged<T>> PaginateQueryAsync<T>(this IQueryable<T> data, int page, int count)
    {
        
        // Set initial page
        if (page <= 0)
        {
            page = 1;
        }

        count = count switch
        {
            <= 0 => 10,
            > 100 => 100,
            _ => count
        };

        var totalCount = await data.CountAsync();
        var totalPages = totalCount <= count ? 1 : (int)Math.Ceiling((double)totalCount / count);
        var result = await data.Skip((page - 1) * count).Take(count).ToListAsync();

        return new Paged<T>(result, page, count, totalPages, totalCount);
    }
    
    /// <summary>
    /// Used for paginating a queryable.
    /// </summary>
    public static async Task<Paged<T>> PaginateQuery<T>(this IQueryable<T> data, int page, int count)
    {
        
        // Set initial page
        if (page <= 0)
        {
            page = 1;
        }

        count = count switch
        {
            <= 0 => 10,
            > 100 => 100,
            _ => count
        };

        var totalCount =  data.Count();
        var totalPages = totalCount <= count ? 1 : (int)Math.Ceiling((double)totalCount / count);
        var result =  data.Skip((page - 1) * count).Take(count).ToList();

        return new Paged<T>(result, page, count, totalPages, totalCount);
    }
}