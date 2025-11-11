namespace Messaging.RabbitMQ.Abstractions.Settings
{
    // TODO: Verificar melhor a questão de Observability (OpenTelemetry). 
    // Deixar a implementação para o futuro, quando tivermos mais clareza sobre como integrar com OpenTelemetry.
    // Acredito que meus conhecimentos ainda sejam limitados nesse aspecto.
    internal interface IObservabilitySettings
    {
        bool Enabled { get; }                   // default: true
        string ActivitySourceName { get; }      // "PMB.Rabbit"
        bool PropagateTraceContext { get; }     // default: true (traceparent)
        bool IncludeCorrelationId { get; }      // default: true (x-correlation-id)
    }
}
