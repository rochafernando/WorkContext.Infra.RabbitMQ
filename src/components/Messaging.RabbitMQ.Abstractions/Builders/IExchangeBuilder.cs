using Messaging.RabbitMQ.Abstractions.Enums;
using Messaging.RabbitMQ.Abstractions.Settings;

namespace Messaging.RabbitMQ.Abstractions.Builders
{
    public interface IExchangeBuilder
    {
        IExchangeBuilder Name(string name);
        IExchangeBuilder Type(ExchangeType type = ExchangeType.Direct);
        IExchangeBuilder Durable(bool durable = true);
        IExchangeBuilder AutoDelete(bool autoDelete = true);
        IExchangeBuilder WithArgument(string key, object value);

        IExchangeSettings Build();
    }
}
