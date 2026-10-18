using Messaging.RabbitMQ.Abstractions.Enums;
using Messaging.RabbitMQ.Abstractions.Settings;

namespace Messaging.RabbitMQ.Settings
{
    public sealed record ExchangeSettings : IExchangeSettings
    {

        public ExchangeSettings(string name
            , bool durable
            , bool autoDelete
            , IDictionary<string, object>? arguments
            , ExchangeType type = ExchangeType.Direct)
        {                
            Name = name;
            Type = type;
            Durable = durable;
            AutoDelete = autoDelete;
            Arguments = arguments;
        }



        public string Name { get; } 

        public ExchangeType Type { get; internal set; }

        public bool Durable { get; }

        public bool AutoDelete { get; }

        public IDictionary<string, object>? Arguments { get; }
    }
}
