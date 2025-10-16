
using System.Data;
using FeedbackSystem.Modules.Feedback.Core.Commands;
using FeedbackSystem.Modules.Feedback.Core.Queries;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Feedback.Api.Controllers
{
    [Route(BasePath + "/moderate")]
    internal class FeedbackModerationController : BaseController
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public FeedbackModerationController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        [HttpPost("update-status")]
        public async Task<ActionResult> UpdateStatusAsync(UpdateFeedbackStatus command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return Ok();
        }
        
        [HttpPost("create-update")]
        public async Task<ActionResult> UpdateAsync(CreateFeedbackUpdate command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return Ok();
        }
        
        [HttpPost("publish")]
        public async Task<ActionResult> TryPublishAsync(TryPublishFeedback query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
        }
             
        [HttpPost("create-category")]
        public async Task<ActionResult> CreateCategoryAsync(CreateCategory command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return Ok();
        }
        [HttpDelete("delete-category")]
        public async Task<ActionResult> DeleteCategoryAsync(DeleteCategory command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return Ok();
        }
        
    }
}