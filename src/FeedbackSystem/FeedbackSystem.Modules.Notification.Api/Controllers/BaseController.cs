using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Notification.Api.Controllers
{
    [EnableCors]
    [ApiController]
    [Route(BasePath )]
    internal abstract class BaseController : ControllerBase
    {
        protected const string BasePath = "api/notification-module";
    }
}