namespace Messaging.RabbitMQ.Abstractions.Topology
{
    public interface ITopologyBuilder
    {
        ITopologyBuilder Exchange(string name, Action<IExchangeBuilder> cfg);
        ITopologyBuilder Queue(string name, Action<IQueueBuilder> cfg);
        ITopologyBuilder Bind(string exchange, string queue, string routingKey,
                              Action<IBindingBuilder>? cfg = null);
        ITopologySettings Build();
    }
}
