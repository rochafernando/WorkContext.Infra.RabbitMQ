using Messaging.RabbitMQ.Abstractions.Serialization;
using System.Text.Json;


namespace Messaging.RabbitMQ.Serialization
{
    public sealed class JsonMessageSerializer : MessageSerializerBase
    {
        public override string ContentType => "application/json";
        public override byte[] Serialize<T>(T message) =>
            JsonSerializer.SerializeToUtf8Bytes(message);
        public override T Deserialize<T>(ReadOnlySpan<byte> body) =>
            JsonSerializer.Deserialize<T>(body)!;
    }
}
