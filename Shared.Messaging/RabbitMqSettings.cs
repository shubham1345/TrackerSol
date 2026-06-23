using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Messaging
{
    public class RabbitMqSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
