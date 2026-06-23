using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Messaging;

namespace Tracker.Order.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IEventPublisher _publisher;

        public OrderController(IEventPublisher publisher)
        {
            _publisher = publisher;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder()
        {
            var evt = new OrderCreatedEvent
            {
                OrderId = 1,
                ProductName = "Laptop"
            };

            await _publisher.PublishAsync("order-queue", evt);

            return Ok("Event published");
        }
    }
}
