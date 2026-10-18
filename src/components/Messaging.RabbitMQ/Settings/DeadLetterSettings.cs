
using Messaging.RabbitMQ.Abstractions.Settings;

namespace Messaging.RabbitMQ.Settings
{

    /// <summary>
    /// Implementação da <see cref="IDeadLetterSettings"/> interface  e fornece configurações para exchanges de dead-letter no RabbitMQ.
    /// </summary>
    public sealed record DeadLetterSettings : IDeadLetterSettings
    {
        /// <summary>
        /// Construtor para a classe <see cref="DeadLetterSettings"/>.
        /// </summary>
        /// <param name="deadLetterExchange"></param>
        /// <param name="deadLetterRoutingKey"></param>
        /// <param name="maxLength"></param>
        /// <param name="ttl"></param>
        public DeadLetterSettings(string? deadLetterExchange
            , string? deadLetterRoutingKey
            , int? maxLength
            , TimeSpan ttl)
        {
            DeadLetterExchange = deadLetterExchange;
            DeadLetterRoutingKey = deadLetterRoutingKey;
            MaxLength = maxLength;
            Ttl = ttl;
        }


        /// <summary>
        /// Retorna o nome da exchange de dead-letter configurada. Se não houver uma exchange configurada, retorna null.
        /// </summary>
        public string? DeadLetterExchange { get; }

        /// <summary>
        /// Retorna a chave de roteamento para a exchange de dead-letter configurada. Se não houver uma chave de roteamento configurada, retorna null.
        /// </summary>
        public string? DeadLetterRoutingKey { get; }

        /// <summary>
        /// Indica o comprimento máximo da fila antes que as mensagens sejam movidas para a exchange de dead-letter. Se não houver um comprimento máximo configurado, retorna null.
        /// </summary>
        public int? MaxLength { get; }

        /// <summary>
        ///  Indica o tempo de vida (TTL) das mensagens na fila antes que sejam movidas para a exchange de dead-letter. 0 significa que as mensagens não expiram. Se não houver um TTL configurado.
        /// </summary>
        public TimeSpan Ttl { get; }
    }
}
