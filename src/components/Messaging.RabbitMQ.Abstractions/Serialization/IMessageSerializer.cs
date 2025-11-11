
namespace Messaging.RabbitMQ.Abstractions.Serialization
{
    public interface IMessageSerializer
    {
        string ContentType { get; }                 // "application/json" | "application/x-protobuf"
        byte[] Serialize<T>(T message);
        T Deserialize<T>(ReadOnlySpan<byte> body);
    }
}
