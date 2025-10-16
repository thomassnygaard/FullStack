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

public class GetTotalLikesHandler : IQueryHandler<GetTotalLikes, TotalLikesDto>
{
    private readonly IRatingRepository _repository;
    private readonly IUserContext _userContext;
    
    public GetTotalLikesHandler(IRatingRepository repository, IUserContext userContext)
    {
        _repository = repository;
        _userContext = userContext;
    }


    public async Task<TotalLikesDto> HandleAsync(GetTotalLikes query)
    {
        var user = _userContext.GetCurrentUser();
        if (user is null)
        {
            throw new InvalidUserException();
        }

        var userId = Guid.Parse(user.Name);
        
        var rating = await _repository.GetAsync(query.ReferenceId);
        if (rating is null)
        {
            throw new RatingNotFoundException(query.ReferenceId);
        }

        var isLiked = rating.IsLiked(userId);
        var totalLikes = rating.TotalLikes();
        return new TotalLikesDto(totalLikes, isLiked);
    }
}