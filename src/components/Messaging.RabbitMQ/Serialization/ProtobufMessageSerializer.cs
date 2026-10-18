using ProtoBuf;

namespace Messaging.RabbitMQ.Serialization
{
    using Messaging.RabbitMQ.Abstractions.Serialization;

    /// <summary>
    /// Provides Protobuf-based serialization and deserialization for messages.
    /// </summary>
    /// <remarks><see cref="ProtobufMessageSerializer"/> Serializa e deserializa mensagens utilizando o formato 
    /// Protocol Buffers (Protobuf). Este serializador é adequado para cenários onde uma codificação de mensagem binária
    /// eficiente é necessária e tanto o remetente quanto o destinatário compartilham as mesmas definições de contrato Protobuf.</remarks>
    public sealed class ProtobufMessageSerializer : MessageSerializerBase
    {
        /// <inheritdoc cref="IMessageSerializer.ContentType" />
        public override string ContentType => "application/x-protobuf";
        /// <inheritdoc cref="IMessageSerializer.Serialize{T}(T)" />
        public override byte[] Serialize<T>(T message)
        {
            using var ms = new MemoryStream();
            Serializer.Serialize(ms, message);
            return ms.ToArray();
        }
        /// <inheritdoc cref="IMessageSerializer.Deserialize{T}(ReadOnlySpan{byte})" />
        public override T Deserialize<T>(ReadOnlySpan<byte> body)
        {
            using var ms = new MemoryStream(body.ToArray());
            return Serializer.Deserialize<T>(ms);
        }
    }
}
