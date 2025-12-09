namespace Messaging.RabbitMQ.Abstractions.Enums
{
    /// <summary>
    /// Define o tipo de estratégia de backoff para tentativas de reenvio de mensagens.
    public enum BackoffStrategy
    {
        /// <summary>
        /// Estratégia de backoff exponencial.
        /// </summary>
        /// <remarks>
        /// A estratégia de backoff exponencial aumenta o tempo de espera entre as tentativas de reenvio de mensagens de forma exponencial.
        /// </remarks>
        Exponential,
        /// <summary>
        /// Estratégia de backoff linear.
        /// </summary>
        Linear
    }
}