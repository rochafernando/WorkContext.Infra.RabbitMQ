namespace Messaging.RabbitMQ.Abstractions.Builder
{
    public interface IExchangeBuilder
    {
        IExchangeBuilder Type(ExchangeType type = ExchangeType.Direct);
        IExchangeBuilder Durable(bool durable = true);
        IExchangeBuilder AutoDelete(bool autoDelete = true);
        IExchangeBuilder WithArgument(string key, object value);
    }
}
