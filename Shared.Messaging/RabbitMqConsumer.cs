

using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Shared.Messaging
{
    public abstract class RabbitMqConsumer<T> : BackgroundService
    {
        private readonly string _queueName;
        private readonly RabbitMqSettings _settings;

        private IConnection? _connection;
        private IChannel? _channel;

        public RabbitMqConsumer(IOptions<RabbitMqSettings> options, string queueName)
        {
            _settings = options.Value;
            _queueName = queueName;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory()
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.Username,
                Password = _settings.Password
            };

            _connection = await factory.CreateConnectionAsync(stoppingToken);
            _channel = await _connection.CreateChannelAsync();

            await _channel.QueueDeclareAsync(
                queue: _queueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);

                    var message = JsonSerializer.Deserialize<T>(json);

                    if (message != null)
                    {
                        await HandleMessageAsync(message);
                    }

                    // ✅ ACK after success
                    await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing message: {ex.Message}");

                    // ❗ Option 1: Retry later
                    await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);

                    // ❗ Option 2 (better later): send to dead-letter queue
                }
            };

            await _channel.BasicConsumeAsync(
                queue: _queueName,
                autoAck: false, // ✅ IMPORTANT
                consumer: consumer);

            // Keep service alive
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_channel != null)
                await _channel.CloseAsync(cancellationToken);

            if (_connection != null)
                await _connection.CloseAsync(cancellationToken);

            await base.StopAsync(cancellationToken);
        }

        protected abstract Task HandleMessageAsync(T message);
    }
}

