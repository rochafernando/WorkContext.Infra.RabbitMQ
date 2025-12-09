using Messaging.RabbitMQ.Abstractions.Serialization;
using ProtoBuf;

namespace Messaging.RabbitMQ.Serialization
{
    public sealed class ProtoMessageSerializer : MessageSerializerBase
    {
        public override string ContentType => "application/x-protobuf";
        public override byte[] Serialize<T>(T message)
        {
            using var ms = new MemoryStream();
            ProtoBuf.Serializer.Serialize(ms, message);
            return ms.ToArray();
        }
        public override T Deserialize<T>(ReadOnlySpan<byte> body)
        {
            using var ms = new MemoryStream(body.ToArray());
            return ProtoBuf.Serializer.Deserialize<T>(ms);
        }
    }
}
