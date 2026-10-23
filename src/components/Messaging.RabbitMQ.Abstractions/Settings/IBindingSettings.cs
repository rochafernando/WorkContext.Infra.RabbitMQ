
namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface IBindingSettings
    {

        /// <summary>
        /// Nome do exchange usado no binding.
        /// </summary>
        /// <remarks>
        /// Quando for usado um exchange do tipo direct o name poder ser uma string vazia para o exchange default. (string.Empty)
        /// </remarks>
        string ExchangeName { get; }


        /// <summary>
        /// Nome da queue usada no binding.
        /// </summary>
        string QueueName { get; }

        /// <summary>
        /// Routing key usada no binding.
        /// </summary>
        /// <remarks>
        /// Pode ser uma string vazia para fanout. (string.Empty)
        /// </remarks>
        string RoutingKey { get; }

        /// <summary>
        /// Argumentos adicionais para o binding.
        /// </summary>
        IDictionary<string, object>? Arguments { get; }
    }
}
