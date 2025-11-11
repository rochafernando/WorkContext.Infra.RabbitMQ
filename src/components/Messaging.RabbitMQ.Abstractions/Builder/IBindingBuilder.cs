namespace Messaging.RabbitMQ.Abstractions.Builder
{
    public interface IBindingBuilder
    {
        IBindingBuilder WithArgument(string key, object value);
    }
}
