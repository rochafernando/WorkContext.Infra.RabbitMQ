using System.Collections;

namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface IQueueSettings
    {
        string Name { get; }

        bool Durable { get; }

        bool Exclusive { get; }

        bool AutoDelete { get; }

        QueueType Type { get; }

        QueueMode Mode { get; }
        IDictionary<string, object> Arguments { get; }
    }
}
