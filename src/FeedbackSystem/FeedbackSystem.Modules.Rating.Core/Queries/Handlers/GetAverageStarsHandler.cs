using FeedbackSystem.Modules.Rating.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;
using FeedbackSystem.Modules.Rating.Core.DAL.Repositories;
using FeedbackSystem.Modules.Rating.Core.DTO;
using FeedbackSystem.Modules.Rating.Core.Exceptions;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Rating.Core.Queries.Handlers;

public class GetAverageStarsHandler : IQueryHandler<GetAverageStars, AverageStarsDto>
{
    private readonly DbSet<StarReadModel> _stars;
    private readonly IUserContext _userContext;

    public GetAverageStarsHandler(RatingReadDbContext context, IUserContext userContext)
    {
        _stars = context.Stars;
        _userContext = userContext;
    }


    public async Task<AverageStarsDto> HandleAsync(GetAverageStars query)
    {
        var user = _userContext.GetCurrentUser();
        if (user is null)
        {
            throw new InvalidUserException();
        }

        var userId = Guid.Parse(user.Name);


        var star = await _stars.Include(x => x.StarItems).SingleOrDefaultAsync(x => x.ReferenceId == query.ReferenceId);
        if (star is null)
        {
            throw new StarNotFoundException(query.ReferenceId);
        }

        var starred = star.StarItems.SingleOrDefault(x => x.UserId == userId);
        var averageStars = star.StarItems.Average(x => x.Value);
        return new AverageStarsDto(averageStars, 0);
    }
}