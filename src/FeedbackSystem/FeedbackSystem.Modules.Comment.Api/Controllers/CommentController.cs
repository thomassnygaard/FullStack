using FeedbackSystem.Modules.Comment.Core.Commands;
using FeedbackSystem.Modules.Comment.Core.DTO;
using FeedbackSystem.Modules.Comment.Core.Queries;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Comment.Api.Controllers;

internal class CommentController : BaseController
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    public CommentController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
    }

    

    [HttpGet("comments")]
    public async Task<ActionResult<Paged<CommentDto>>> CommentsAsync([FromQuery]GetComments query )
    {
        var result = await _queryDispatcher.QueryAsync(query);
        return Ok(result);
    }

    [HttpGet("total-comments")]
    public async Task<ActionResult<int>> TotalCommentsAsync([FromQuery]GetTotalComments query )
    {
        var result = await _queryDispatcher.QueryAsync(query);
        return Ok(result);
    }


    
    [Authorize]
    [HttpPost("create")]
    public async Task<ActionResult> CreateAsync(CreateComment command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return Ok();
    }

    [Authorize]
    [HttpDelete("delete")]
    public async Task<ActionResult> DeleteAsync(DeleteComment command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return Ok();
    }
    
}