using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Messaging
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(string queueName, T message);
    }
}
