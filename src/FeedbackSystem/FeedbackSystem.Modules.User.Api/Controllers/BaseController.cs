using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.User.Api.Controllers;

[EnableCors]
[ApiController]
[Route(BasePath )]
internal abstract class BaseController : ControllerBase
{
    protected const string BasePath = "api/user-module";
}