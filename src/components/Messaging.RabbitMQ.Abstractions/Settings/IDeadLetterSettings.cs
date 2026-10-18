namespace Messaging.RabbitMQ.Abstractions.Settings
{
    /// <summary>
    /// Interface para definir as configurações de Dead Letter para uma fila no RabbitMQ.
    /// </summary>

    public interface IDeadLetterSettings
    {

        /// <summary>
        /// Define o nome do exchange de Dead Letter para a fila. Se não for especificado, a fila não terá suporte a Dead Letter.
        /// </summary>
        string? DeadLetterExchange { get; }

        /// <summary>
        /// Define a chave de roteamento para mensagens que serão enviadas para o Dead Letter Exchange. Se não for especificado, a chave de roteamento padrão será usada.
        /// </summary>

        string? DeadLetterRoutingKey { get; }

        /// <summary>
        /// Tamanho máximo da fila antes que as mensagens sejam enviadas para o Dead Letter Exchange. Se não for especificado, não há limite de tamanho.
        /// </summary>
        int? MaxLength { get; }

        /// <summary>
        /// Define o tempo de vida (TTL) das mensagens na fila antes que sejam enviadas para o Dead Letter Exchange. Se não for especificado, as mensagens não terão um TTL definido.
        /// </summary>
        TimeSpan Ttl { get; }
    }
}
