using Messaging.RabbitMQ.Abstractions.Builders;
using Messaging.RabbitMQ.Abstractions.Settings;

namespace Messaging.RabbitMQ.Topology.Builders
{
    using Messaging.RabbitMQ.Settings;
    public sealed class BindingBuilder : IBindingBuilder
    {

        private IBindingSettings _settings = new BindingSettings(exchangeName: "", queueName: "", routingKey: "", arguments: null);

        public IBindingSettings Build()
        {
            return _settings;
        }

        public IBindingBuilder Exchange(string exchangeName)
        {
            _settings = new BindingSettings(exchangeName: exchangeName
                , queueName: _settings.QueueName
                , routingKey: _settings.RoutingKey
                , arguments: _settings.Arguments);
            return this;
        }

        public IBindingBuilder Queue(string queueName)
        {
            _settings = new BindingSettings(exchangeName: _settings.ExchangeName
                , queueName: queueName
                , routingKey: _settings.RoutingKey
                , arguments: _settings.Arguments);
            return this;
        }

        public IBindingBuilder RoutingKey(string routingKey)
        {
            _settings = new BindingSettings(exchangeName: _settings.ExchangeName
                , queueName: _settings.QueueName
                , routingKey: routingKey
                , arguments: _settings.Arguments);
            return this;
        }

        public IBindingBuilder WithArgument(string key, object value)
        {
            var arguments = _settings.Arguments != null
                ? new Dictionary<string, object>(_settings.Arguments)
                : new Dictionary<string, object>();
            arguments[key] = value;
            
            _settings = new BindingSettings(exchangeName: _settings.ExchangeName
                , queueName: _settings.QueueName
                , routingKey: _settings.RoutingKey
                , arguments: arguments);

            return this;
        }
    }
}
