namespace Messaging.RabbitMQ.Abstractions.Enums
{
    /// <summary>
    /// Representa os tipos de Fila suportados pelo RabbitMQ.
    /// </summary>
    public enum QueueType
    {
        /// <summary>
        /// Fila clássica do RabbitMQ.
        /// </summary>
        /// <remarks>
        /// A fila clássica do RabbitMQ é o tipo de fila mais simples e amplamente utilizado. Ela armazena mensagens em uma única fila e as entrega aos consumidores na ordem em que foram recebidas.
        /// </remarks>
        Classic,
        /// <summary>
        /// Fila de Quorum do RabbitMQ.
        /// </summary>
        /// <remarks>
        /// A fila de Quorum do RabbitMQ é um tipo de fila que garante a entrega de mensagens mesmo em caso de falhas. Ela utiliza um mecanismo de consenso para garantir que as mensagens sejam armazenadas em múltiplas réplicas.
        /// </remarks>
        Quorum
    }
}
