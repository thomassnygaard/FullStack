using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.Image.Api.Controllers
{
    
    [EnableCors]
    [ApiController]
    [Route(BasePath )]
    public abstract class BaseController : ControllerBase
    {
        protected const string BasePath = "api/image-module";
    }
}