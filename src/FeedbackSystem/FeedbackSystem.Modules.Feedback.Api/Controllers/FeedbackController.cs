

using System.Security.Claims;
using FeedbackSystem.Modules.Feedback.Core.Commands;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Modules.Feedback.Core.Queries;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Feedback.Api.Controllers
{
    [Route(BasePath)]
    internal class FeedbackController : BaseController
    {

        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;


        public FeedbackController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        [HttpGet("get")]
        public async Task<ActionResult>  Get([FromQuery]GetFeedback query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
        }
        
        [HttpGet("get-title")]
        public async Task<ActionResult>  GetTitle([FromQuery]GetFeedbackTitle query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
        }
        
        [Authorize]
        [HttpPost("create")]
        public async Task<ActionResult> CreateAsync(CreateFeedback command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return CreatedAtAction(nameof(Get), new {id = command.Id}, null);
        }
        
        
        [HttpPost("ping")]
        public async Task<ActionResult> PingAsync(PingFeedback command)
        { 
            await _commandDispatcher.DispatchAsync(command);
            return Ok();
        }
        
        
        [Authorize]
        [HttpDelete("delete")]
        public async Task<ActionResult> DeleteAsync(DeleteFeedback command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return Ok();
        }

        [HttpGet]
        [Route("feedbacks")]
        public async Task<ActionResult<Paged<FeedbackDto>>> FeedbacksAsync([FromQuery]BrowseFeedbacks query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
            
        }
        
        [HttpGet]
        [Route("categories")]
        public async Task<ActionResult<Paged<CategoryDto>>> CategoriesAsync([FromQuery]GetCategories query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
        }
        
        [HttpGet]
        [Route("all-categories")]
        public async Task<ActionResult<Paged<CategoryDto>>> AllCategoriesAsync([FromQuery]GetAllCategories query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
        }

        [HttpGet]
        [Route("updates")]
        public async Task<ActionResult<Paged<FeedbackDto>>> UpdatesAsync([FromQuery]BrowseUpdates query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return Ok(result);
            
        }
    }
}