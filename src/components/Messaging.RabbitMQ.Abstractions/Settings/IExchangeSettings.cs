using Messaging.RabbitMQ.Abstractions.Enums;

namespace Messaging.RabbitMQ.Abstractions.Settings
{
    /// /// <summary>
    /// Representa as configurações de uma exchange no RabbitMQ.
    // </summary>
    /// <remarks>
    /// Esta interface define as propriedades necessárias para configurar uma exchange incluindo seu nome,
    /// tipo, durabilidade, comportamento de exclusão automática e quaisquer argumentos adicionais. Implementações desta interface são
    /// normalmente usadas para descrever as características de uma exchange ao configurar a infraestrutura de mensagens.
    /// </remarks>

    public interface IExchangeSettings
    {
        /// <summary>
        /// Define o nome da exchange no RabbitMQ.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Define o tipo da exchange no RabbitMQ.
        /// </summary>
        /// <remarks>
        /// É possível escolher entre os tipos padrão do RabbitMQ, como Direct, Fanout, Topic e Headers.
        /// São utilizados para determinar como as mensagens são roteadas para as filas vinculadas.
        /// </remarks>
        ExchangeType Type { get; }

        /// <summary>
        /// Indica se a exchange deve ser durável.
        /// 
        /// </summary>
        bool Durable { get; }

        /// <summary>        
        /// Indica se a exchange deve ser excluída automaticamente quando não estiver mais em uso.
        /// </summary>
        bool AutoDelete { get; }

        IDictionary<string, object>? Arguments { get; }
    }
}
