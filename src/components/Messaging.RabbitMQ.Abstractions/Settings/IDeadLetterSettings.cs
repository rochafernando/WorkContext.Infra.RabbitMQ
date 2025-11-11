namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface IDeadLetterSettings
    {
        string? DeadLetterExchange { get; }

        string? DeadLetterRoutingKey { get; }

        int? MaxLength { get; }

        TimeSpan Ttl { get; }
    }
}
