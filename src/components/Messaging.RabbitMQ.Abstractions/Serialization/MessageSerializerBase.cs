
namespace Messaging.RabbitMQ.Abstractions.Serialization
{
    public abstract class MessageSerializerBase : IMessageSerializer
    {
        public abstract string ContentType { get; }

        public abstract T Deserialize<T>(ReadOnlySpan<byte> body);        

        public abstract byte[] Serialize<T>(T message);
    }
}
