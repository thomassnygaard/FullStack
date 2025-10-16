using FeedbackSystem.Modules.Rating.Core.Commands;
using FeedbackSystem.Modules.Rating.Core.Queries;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Rating.Api.Controllers
{
    [Route(BasePath+"/rating")]
    internal class RatingController : BaseController
    {

        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;
        public RatingController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }
        
        [HttpPost("like")]
        public async Task<ActionResult> LikeAsync(CreateRatingItem command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return Ok();
        }

        [HttpGet("total-likes")]
        public async Task<ActionResult<int>> GetAsync([FromQuery]GetTotalLikes query)

        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
        }
    }
}