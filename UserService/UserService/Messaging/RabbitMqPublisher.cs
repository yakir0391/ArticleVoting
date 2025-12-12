using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UserService.Models;

namespace UserService.Messaging
{
    public class RabbitMqPublisher
    {
        /*private readonly IConfiguration _config;

        public RabbitMqPublisher(IConfiguration config)
        {
            _config = config;
        }

        public async Task PublishUserDeleted(int userId)
        {
            ConnectionFactory factory = new ConnectionFactory()
            {
                HostName = _config["RabbitMQ:Host"],
                UserName = _config["RabbitMQ:User"],
                Password = _config["RabbitMQ:Password"]
            };

            using IConnection connection = await factory.CreateConnectionAsync();
            using IChannel channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: "user_deleted",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var _body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { userId }));

            await channel.BasicPublishAsync<BasicProperties>(
                exchange: string.Empty,
                routingKey: "user_deleted",
                mandatory: false,
                basicProperties: null,
                body: _body );
        }*/

        private readonly IConnection _connection;
        private IChannel _channel;
        private readonly IConfiguration _config;
        private readonly string _queueName = "user_deleted";

        public RabbitMqPublisher(IConfiguration config)
        {
            _config = config;
            _connection = GetConnection().Result;
        }

        private async Task<IConnection> GetConnection()
        {
            int retryCount = 0;
            const int maxRetries = 5;
            const int delayMs = 5000; 

            while (retryCount < maxRetries)
            {
                try
                {
                    var factory = new ConnectionFactory()
                    {
                        HostName = _config["RabbitMQ:Host"],
                        UserName = _config["RabbitMQ:User"],
                        Password = _config["RabbitMQ:Password"],
                    };


                    return await factory.CreateConnectionAsync();
                }
                catch (BrokerUnreachableException ex)
                {
                    retryCount++;
                    if (retryCount >= maxRetries)
                    {
                        return null; 
                    }
                    Task.Delay(delayMs).Wait(); 
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            return null;
        }

        public async Task PublishUserDeleted(int userId)
        {
            if (_connection == null)
            {
                return;
            }

            try
            {
                _channel = await _connection.CreateChannelAsync();

                await _channel.QueueDeclareAsync(
                    queue: _queueName,
                    durable: false,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                var _body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {UserId = userId }));
                var prop = new BasicProperties();

                await _channel.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: _queueName,
                    mandatory: false,
                    basicProperties: prop,
                    body: _body);

                Console.WriteLine($"RabbitMQ: Message published for UserDeleted: {userId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during RabbitMQ publish for user {userId}: {ex.Message}");
            }
        }

        public void Dispose()
        {
            try
            {
                _connection?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing RabbitMQ connection: {ex.Message}");
            }
        }
    }
}
