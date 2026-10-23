using Messaging.RabbitMQ.Abstractions.Settings;

namespace Messaging.RabbitMQ.Abstractions.Builders
{
    public interface IBindingBuilder
    {

        IBindingBuilder Exchange(string exchangeName);

        IBindingBuilder Queue(string queueName);

        IBindingBuilder RoutingKey(string routingKey);

        IBindingBuilder WithArgument(string key, object value);

        IBindingSettings Build();
    }
}
