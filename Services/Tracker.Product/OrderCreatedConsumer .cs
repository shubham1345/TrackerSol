using Microsoft.Extensions.Options;
using Shared.Messaging;

namespace Tracker.Product
{
    public class OrderCreatedConsumer : RabbitMqConsumer<OrderCreatedEvent>
    {
        public OrderCreatedConsumer(IOptions<RabbitMqSettings> options)
            : base(options, "order-queue")
        {
        }

        protected override Task HandleMessageAsync(OrderCreatedEvent message)
        {
            Console.WriteLine($"Received Order: {message.OrderId}");

            // 👉 update stock here

            return Task.CompletedTask;
        }
    }
}