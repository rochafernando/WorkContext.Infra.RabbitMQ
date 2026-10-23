
using Messaging.RabbitMQ.Abstractions.Settings;

namespace Messaging.RabbitMQ.Settings
{
    public sealed record BindingSettings : IBindingSettings
    {

        public BindingSettings(string exchangeName
            , string queueName
            , string routingKey
            , IDictionary<string, object>? arguments = null)
        {
            ExchangeName = exchangeName;
            QueueName = queueName;
            RoutingKey = routingKey;
            Arguments = arguments;
        }

        public string ExchangeName { get; }

        public string QueueName { get; }

        public string RoutingKey { get; }
        public IDictionary<string, object>? Arguments { get; }
    }
}
