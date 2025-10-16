using FeedbackSystem.Modules.Rating.Core.Commands;
using FeedbackSystem.Modules.Rating.Core.Queries;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Rating.Api.Controllers;
[Route(BasePath+"/star")]
internal class StarController : BaseController
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    public StarController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
    }
    
    [HttpPost("star")]
    public async Task<ActionResult> StarAsync(CreateStarItem command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return Ok();
    }

    [HttpGet("average-stars")]
    public async Task<ActionResult<double>> GetAsync([FromQuery]GetAverageStars query)

    {
        var result = await _queryDispatcher.QueryAsync(query);
        return Ok(result);
    }
}