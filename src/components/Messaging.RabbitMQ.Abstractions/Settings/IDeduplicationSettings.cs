namespace Messaging.RabbitMQ.Abstractions.Settings
{
    //TODO: Implementar deduplicação de mensagens (idempotência) no RabbitMQ.
    // Pesquisar soluções existentes, como plugins ou abordagens customizadas.
    // Avaliar o impacto na performance e na complexidade do sistema.
    // Ver como ficaria a implementação combinada com o Redis ou se aprofundar mais no Message Store.
    internal interface IDeduplicationSettings
    {
        string IdHeader { get; }                // "x-deduplication-id"
        TimeSpan Ttl { get; }                   // TTL no store de dedup
    }
}
