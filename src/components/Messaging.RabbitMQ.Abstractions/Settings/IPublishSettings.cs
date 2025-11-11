using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.RabbitMQ.Abstractions.Settings
{
    public interface IPublishSettings
    {
        bool Mandatory { get; }                 // default: false
        bool UsePublisherConfirms { get; }      // default: false
        TimeSpan ConfirmTimeout { get; }        // default: 5s
    }
}
