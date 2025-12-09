namespace Messaging.RabbitMQ.Abstractions.Enums
{     /// <summary>
      /// Representa os modos de Fila suportados peloa Rabbit
      /// </summary>
    public enum QueueMode
    {
        /// <summary>
        /// Modo padrão da fila.
        /// </summary>
        /// <remarks>
        /// O modo padrão da fila é o comportamento padrão do RabbitMQ, onde as mensagens são armazenadas em uma fila e processadas na ordem em que foram recebidas.
        /// </remarks>
        Default,
        /// <summary>
        /// Modo preguiçoso da fila.
        /// </summary>
        /// <remarks>
        /// O modo preguiçoso da fila é uma otimização que permite que as mensagens sejam armazenadas em disco em vez de na memória, reduzindo o uso de memória.
        /// </remarks>
        Lazy
    }
}
