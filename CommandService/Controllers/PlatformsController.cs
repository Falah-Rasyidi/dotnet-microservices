using Microsoft.AspNetCore.Mvc;

namespace CommandService.Controllers
{
    [ApiController]
    [Route("commands/[controller]")]
    public class PlatformsController : ControllerBase
    {
        [HttpPost]
        public IActionResult Index()
        {
            Console.WriteLine("Hit POST /commands/platforms");

            return Ok("Inbound test working!");
        }
    }
}
