using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Messaging
{
    public class OrderCreatedEvent
    {
        public int OrderId { get; set; }
        public string ProductName { get; set; }
    } 
}
