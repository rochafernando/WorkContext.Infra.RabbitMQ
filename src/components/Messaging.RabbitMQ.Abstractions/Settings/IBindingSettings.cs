
namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface IBindingSettings
    {
        string Exchange { get; }
        string Queue { get; }
        string RoutingKey { get; }                   // pode ser "" pra fanout
        IDictionary<string, object>? Arguments { get; }
    }
}
