using Microsoft.AspNetCore.Mvc;

namespace Twitch.Shared.Controllers
{
    [ApiController]
    [Route("api/twitch")]
    public abstract class TwitchControllerBase : ControllerBase
    { }
}
