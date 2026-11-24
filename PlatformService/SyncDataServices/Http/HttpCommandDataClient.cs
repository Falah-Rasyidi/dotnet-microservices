using PlatformService.Dtos;
using System.Text;
using System.Text.Json;

namespace PlatformService.SyncDataServices.Http
{
    public class HttpCommandDataClient(HttpClient client, IConfiguration configuration) : ICommandDataClient
    {
        public async Task SendPlatformToCommand(PlatformReadDto platform)
        {
            var httpContent = new StringContent(
                JsonSerializer.Serialize(platform),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync($"{configuration["CommandService"]}", httpContent);

            if (!response.IsSuccessStatusCode)
                Console.WriteLine("POST to CommandService FAILED");
            else
                Console.WriteLine("POST to CommandService SUCCEEDED");
        }
    }
}
