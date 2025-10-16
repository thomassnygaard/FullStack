using FeedbackSystem.Modules.DevOps.Core.Entities;
using FeedbackSystem.Modules.DevOps.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.DevOps.Api.Controllers
{

    internal class DevOpsController : BaseController
    {
        private readonly DevOpsService _service;

            // Test Module
            public DevOpsController(DevOpsService service)
            {
                _service = service;
            }

            [HttpGet]
            public async Task<IActionResult> test()
            {
                var result = await _service.GetWorkItemAsync(5);
                Console.WriteLine(result.Url);
                return Ok();
            }
    }
}