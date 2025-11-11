namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface IRetrySettings
    {
        int MaxAttempts { get; }                // default: 5
        TimeSpan BackoffBase { get; }           // default: 2s
        double BackoffFactor { get; }           // default: 2.0
        BackoffStrategy Kind { get; }               // default: Exponential
        TimeSpan? MaxDelay { get; }             // opcional
        bool UseDeadLetterAfterMax { get; }     // default: true
    }
}
