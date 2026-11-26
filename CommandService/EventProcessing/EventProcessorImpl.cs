using AutoMapper;
using CommandService.Data;
using CommandService.Dtos;
using CommandService.Models;
using System.Text.Json;

namespace CommandService.EventProcessing
{
    enum EventType
    {
        PlatformPublished,
        Undetermined
    }

    public class EventProcessorImpl(IServiceScopeFactory scopeFactory, IMapper mapper) : IEventProcessor
    {
        public void ProcessEvent(string message)
        {
            var eventType = DetermineEvent(message);

            switch (eventType)
            {
                case EventType.PlatformPublished:
                    Console.WriteLine("Received message of type 'platform published'");
                    AddPlatform(message);
                    break;
                default:
                    Console.WriteLine("Received message of type 'undetermined'");
                    break;
            }
        }

        private EventType DetermineEvent(string notificationMessage)
        {
            var eventType = JsonSerializer.Deserialize<GenericEventDto>(notificationMessage);

            return eventType.Event switch
            {
                "Platform_Published" => EventType.PlatformPublished,
                _ => EventType.Undetermined,
            };
        }

        private void AddPlatform(string platformPublishedMessage)
        {
            using var scope = scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<ICommandRepo>();

            var platform = JsonSerializer.Deserialize<PlatformPublishedDto>(platformPublishedMessage);
            try
            {
                var plat = mapper.Map<Platform>(platform);
                if (!repo.ExternalPlatformExists(plat.ExternalID))
                {
                    repo.CreatePlatform(plat);
                    repo.SaveChanges();
                }
                else
                {
                    Console.WriteLine("Platform already exists");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Couldn't add platform to db: {ex.Message}");
            }
        }
    }
}
