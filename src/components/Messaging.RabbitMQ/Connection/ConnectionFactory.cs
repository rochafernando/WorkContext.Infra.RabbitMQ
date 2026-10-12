using Messaging.RabbitMQ.Abstractions.Settings;
using RabbitMQ.Client;

namespace Messaging.RabbitMQ.Connection
{
    public sealed class ConnectionFactory
    {
        private readonly IConnectionSettings _settings;

        public ConnectionFactory(IConnectionSettings settings) => _settings = settings;


        /// <summary>
        /// Cria a conexão com o RabbitMQ usando as configurações fornecidas.
        /// </summary>
        /// <returns></returns>
        public async Task<IConnection> Create()
        {
            var factory = new global::RabbitMQ.Client.ConnectionFactory
            {
                UserName = _settings.Username,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost,
                AutomaticRecoveryEnabled = _settings.AutomaticRecoveryEnabled,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(_settings.NetworkRecoveryIntervalSeconds),                
            };

            string providerName = _settings.ProviderName ?? "default-provider-Messaging.RabbitMQ";

            return await factory.CreateConnectionAsync(GetServers(), providerName);
        }


        /// <summary>
        ///   Faz a lista de servidores a partir das configurações fornecidas.
        /// </summary>
        /// <remarks>
        /// <para><strong>Evolução Futura:</strong> Considerar a migração para <see cref="AmqpTcpEndpoint.ParseMultiple"/>.</para>
        /// </remarks>
        private List<AmqpTcpEndpoint> GetServers()
        {            
            return _settings.Servers
                .Select(b => AmqpTcpEndpoint.Parse(b))
                .ToList();
        }
    }
}
