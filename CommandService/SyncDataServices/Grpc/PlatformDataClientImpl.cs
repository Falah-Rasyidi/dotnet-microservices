using AutoMapper;
using CommandService.Models;
using Grpc.Net.Client;
using PlatformService;

namespace CommandService.SyncDataServices.Grpc
{
    public class PlatformDataClientImpl(IConfiguration config, IMapper mapper) : IPlatformDataClient
    {
        public IEnumerable<Platform> ReturnAllPlatforms()
        {
            Console.WriteLine($"Calling GRPC Service {config["GrpcPlatform"]}");

            var channel = GrpcChannel.ForAddress(config["GrpcPlatform"]);
            var client = new GrpcPlatform.GrpcPlatformClient(channel);
            var request = new GetAllRequest();

            try
            {
                var reply = client.GetAllPlatforms(request);

                return mapper.Map<IEnumerable<Platform>>(reply.Platform);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Couldn't call GRPC server: {ex}");
                return [];
            }
        }
    }
}
