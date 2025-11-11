using Messaging.RabbitMQ.Abstractions.Settings;

namespace Messaging.RabbitMQ.Abstractions.Topology
{
    
        public interface ITopologySettings
        {
            IReadOnlyCollection<IExchangeSettings> Exchanges { get; }
            IReadOnlyCollection<IQueueSettings> Queues { get; }
            IReadOnlyCollection<IBindingSettings> Bindings { get; }
        }
    
}
