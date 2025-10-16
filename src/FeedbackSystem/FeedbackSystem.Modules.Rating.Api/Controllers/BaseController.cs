using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Rating.Api.Controllers
{
    [EnableCors]
    [ApiController]
    [Route(BasePath)]
    internal abstract class BaseController : ControllerBase
    {
        protected const string BasePath = "api/rating-module";
    }
}