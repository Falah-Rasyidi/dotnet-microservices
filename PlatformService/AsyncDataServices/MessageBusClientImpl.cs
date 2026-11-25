using PlatformService.Dtos;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace PlatformService.AsyncDataServices
{
    public class MessageBusClientImpl : IMessageBusClient
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;

        private MessageBusClientImpl(IConnection connection, IChannel channel)
        {
            _connection = connection;
            _channel = channel;
        }

        public static async Task<MessageBusClientImpl> ConnectToRabbitMQ()
        {
            IConnection? connection = null;
            IChannel? channel = null;

            var config = new ConfigurationManager();

            var factory = new ConnectionFactory
            {
                HostName = config["RabbitMQHost"],
                Port = int.Parse(config["RabbitMQPort"])
            };

            try
            {
                connection = await factory.CreateConnectionAsync();
                channel = await connection.CreateChannelAsync();

                await channel.ExchangeDeclareAsync(exchange: "trigger", type: ExchangeType.Fanout);

                connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdown;

                Console.WriteLine("Connected to message bus");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Couldn't connect to message bus: {ex.Message}");
            }

            return new MessageBusClientImpl(connection, channel);
        }

        public void PublishNewPlatform(PlatformPublishedDto platform)
        {
            var message = JsonSerializer.Serialize(platform);

            if (_connection.IsOpen)
            {
                Console.WriteLine("Sending message");
                SendMessage(message);
            }
            else
            {
                Console.WriteLine("Connection closed. Didn't send message");
            }
        }

        private async void SendMessage(string message)
        {
            var body = Encoding.UTF8.GetBytes(message);

            await _channel.BasicPublishAsync(exchange: "trigger", routingKey: "", mandatory: true, basicProperties: new BasicProperties(), body: body);

            Console.WriteLine($"Send {message}");
        }

        private async void Dispose()
        {
            Console.WriteLine("Message bus disposed");

            if (_channel.IsOpen)
            {
                await _channel.CloseAsync();
                await _connection.CloseAsync();
            }
        }

        private static Task RabbitMQ_ConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            Console.WriteLine("RabbitMQ shutdown");
            return Task.CompletedTask;
        }
    }
}
