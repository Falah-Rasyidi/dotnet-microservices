using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PlatformService.AsyncDataServices;
using PlatformService.Data;
using PlatformService.Dtos;
using PlatformService.Models;
using PlatformService.SyncDataServices.Http;

namespace PlatformService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlatformsController(IPlatformRepo repo, IMapper mapper, ICommandDataClient commandDataClient, IMessageBusClient messageBusClient) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<PlatformReadDto>> GetPlatforms()
        {
            var platforms = repo.GetAllPlatforms();

            return Ok(mapper.Map<IEnumerable<PlatformReadDto>>(platforms));
        }

        [HttpGet("{id}", Name = "GetPlatformByID")]
        public ActionResult<PlatformReadDto> GetPlatformByID(int id)
        {
            var platform = repo.GetPlatformByID(id);

            if (platform is null)
                return NotFound();

            return Ok(mapper.Map<PlatformReadDto>(platform));
        }

        // After creating the resource, return the URI where it can be found, the resource's ID, and resource itself
        [HttpPost]
        public async Task<ActionResult<PlatformReadDto>> CreatePlatform(PlatformCreateDto platformCreateDto)
        {
            var platformModel = mapper.Map<Platform>(platformCreateDto);
            repo.CreatePlatform(platformModel);
            repo.SaveChanges();

            var platformRead = mapper.Map<PlatformReadDto>(platformModel);

            // Synchronous
            try
            {
                await commandDataClient.SendPlatformToCommand(platformRead);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error sending platform: {e.Message}");
            }

            // Asynchronous
            try
            {
                var platform = mapper.Map<PlatformPublishedDto>(platformRead);
                platform.Event = "Platform_Published";
                messageBusClient.PublishNewPlatform(platform);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Couldn't send platform asynchronously: {e.Message}");
            }

            return CreatedAtRoute(nameof(GetPlatformByID), new { ID = platformRead.PlatformID }, platformRead);
        }
    }
}
