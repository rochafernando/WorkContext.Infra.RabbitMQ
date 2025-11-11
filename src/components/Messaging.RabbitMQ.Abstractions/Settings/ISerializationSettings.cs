using Messaging.RabbitMQ.Abstractions.Serialization;
using System.Text;

namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface ISerializationSettings
    {
        IMessageSerializer Serializer { get; }
        string ContentType { get; }             // e.g. "application/json"
        Encoding Encoding { get; }              // UTF8
    }
}
