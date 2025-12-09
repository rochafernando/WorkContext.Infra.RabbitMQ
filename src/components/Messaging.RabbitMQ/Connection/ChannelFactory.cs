using RabbitMQ.Client;

namespace Messaging.RabbitMQ.Connection
{
    public sealed class ChannelFactory
    {
        private readonly ConnectionFactory _connFactory;
        public ChannelFactory(ConnectionFactory f) => _connFactory = f;

        public async Task<IChannel> CreateChannel(IConnection connection)
        {
            connection = await _connFactory.Create();
            return await connection.CreateChannelAsync();
        }
    }
}
