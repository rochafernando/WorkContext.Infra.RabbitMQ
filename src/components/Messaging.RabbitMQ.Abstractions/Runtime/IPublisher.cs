namespace Messaging.RabbitMQ.Abstractions.Runtime
{
    public interface IPublisher<T>
    {
        Task<bool> PublishAsync(
        T message,
        string exchange,
        string routingKey,
        string? messageId = null,
        IDictionary<string, object>? headers = null,
        CancellationToken ct = default);
    }
}
