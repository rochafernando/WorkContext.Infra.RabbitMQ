using RMQC= RabbitMQ.Client;

namespace Messaging.RabbitMQ.Abstractions.Runtime
{
    public interface IBasicPropertiesFactory
    {
        RMQC.IBasicProperties Create(RMQC.IChannel channel, Action<RMQC.IBasicProperties>? enrich = null);
    }
}
