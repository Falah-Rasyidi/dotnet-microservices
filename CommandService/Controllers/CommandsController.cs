using AutoMapper;
using CommandService.Data;
using CommandService.Dtos;
using CommandService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CommandService.Controllers
{
    [ApiController]
    [Route("commands/platforms/{platformId}/[controller]")]
    public class CommandsController(ICommandRepo repo, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<CommandReadDto>> GetCommandsForPlatform(int platformID)
        {
            Console.WriteLine($"Hit GET /commands/platforms/{platformID}/commands");

            if (!repo.PlatformExists(platformID))
                return NotFound();

            var commands = repo.GetCommandsForPlatform(platformID);

            return Ok(mapper.Map<IEnumerable<CommandReadDto>>(commands));
        }

        [HttpGet("{commandID}", Name = "GetCommandForPlatform")]
        public ActionResult<CommandReadDto> GetCommandForPlatform(int platformID, int commandID)
        {
            Console.WriteLine($"Hit GET /commands/platforms/{platformID}/commands/{commandID}");

            if (!repo.PlatformExists(platformID))
                return NotFound();

            var command = repo.GetCommand(platformID, commandID);

            if (command is null)
                return NotFound();

            return Ok(mapper.Map<CommandReadDto>(command));
        }

        [HttpPost]
        public ActionResult<CommandReadDto> CreateCommandForPlatform(int platformID, CommandCreateDto command)
        {
            Console.WriteLine($"Hit POST /commands/platforms/{platformID}/commands");

            if (!repo.PlatformExists(platformID))
                return NotFound();

            var newCommand = mapper.Map<Command>(command);

            repo.CreateCommand(platformID, newCommand);
            repo.SaveChanges();

            var commandRead = mapper.Map<CommandReadDto>(newCommand);

            return CreatedAtRoute(nameof(GetCommandForPlatform), new { platformID = platformID, commandID = commandRead.CommandID }, commandRead);
        }
    }
}
