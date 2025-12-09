namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface IConnectionSettings
    {
        /// <summary>
        /// Recebe a lista de servidores RabbitMQ 
        /// </summary>
        /// <remarks>
        /// Recebe em formato de array de strings, onde cada string representa um servidor no formato "host:port".
        /// Ele representa enderços possíveis de conexão.(hosts do cluster de servidores RabbitMQ).
        /// <example>Exemplos de formatos aceitos:
        ///     <code>["host1:5672","host2:5672"]</code> 
        ///     <code>["rabbitmq-svc-cip.messaging-infra.svc.cluster.local:5672","rabbitmq-svc-cip.messaging-infra2.svc.cluster.local:5672"] </code>
        /// </example>
        /// 
        /// Importante ressaltar que a ordem dos servidores na lista não é relevante uma vez que a ideia da lista 
        /// de servidores é prover alta disponibilidade e balanceamento de carga.
        /// O cliente usa essa lista pra tentar se conectar automaticamente a outro nó do cluster se o primeiro estiver indisponível.
        /// Lembrando que devem ser sempre redundantes e idênticos em configuração, vhosts, etc.
        /// 
        ///  
        /// </remarks>

        string[] Servers { get; }

        /// <summary>
        ///     Virtual Host do RabbitMQ.
        /// </summary>
        /// <remarks>
        /// Os servidores listados em <see cref="Servers"/> baseados em Quorum Nodes, compartilham o mesmo Virtual Host.
        /// Esse valor é sempre o mesmo para todos os servidores na lista.
        /// Escopo: <b>Connection-Level</b><br/>
        /// </remarks>
        /// <value>
        /// Valor padrão: <c>/</c>.
        /// </value>
        string VirtualHost { get; }

        /// <summary>
        ///    Usuário para autenticação no RabbitMQ.
        /// </summary>
        /// <remarks>
        /// Escopo: <b>Connection-Level</b><br/>
        /// </remarks>
        string Username { get; }
        /// <summary>
        /// Password para autenticação no RabbitMQ.
        /// </summary>
        /// <remarks>
        /// Escopo: <b>Connection-Level</b><br/>
        /// </remarks>
        string Password { get; }

        /// <summary>
        /// Configuração de recuperação automática de conexão.
        /// </summary>
        /// <remarks>
        /// Escopo: <b>Connection-Level</b><br/>
        /// Nativo do cliente RabbitMQ, quando habilitado, tenta restabelecer a conexão automaticamente em caso de falhas.
        /// Recnonecta-se a todos os servidores listados em <see cref="Servers"/> em ordem, aguardando o intervalo definido em <see cref="NetworkRecoveryIntervalSeconds"/>.
        /// Lembrando que tentará recriar canais, exchanges, queues e consumidores estavam ativos antes.
        /// </remarks>
        /// /// <value>
        /// Valor padrão: <c>true</c>.
        /// </value>
        bool AutomaticRecoveryEnabled { get; }

        /// <summary>
        /// Intervalo de tempo em segundos entre tentativas de recuperação de conexão.
        /// </summary>
        /// <remarks>
        /// Escopo: <b>Connection-Level</b><br/>
        /// <example> Uso interno:
        /// <code>factory.NetworkRecoveryInterval = TimeSpan.FromSeconds(10);</code>
        /// </example>
        /// </remarks>
        int NetworkRecoveryIntervalSeconds { get; }

        /// <summary>
        /// UM delay adicional para tentar abrir uma nova conexão manualmente, fora do recovery automático)
        /// </summary>
        /// <remarks>
        /// Escopo: <b>Connection-Level</b><br/>
        /// </remarks>
        TimeSpan RetryDelay { get; }      // backoff base

        /// <summary>
        ///  Nome do provedor de mensageria que esta sendo utilizado.
        /// </summary>

        public string ProviderName { get; }
    }
}
