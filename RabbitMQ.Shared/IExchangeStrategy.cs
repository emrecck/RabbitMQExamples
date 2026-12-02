using System;

namespace RabbitMQ.Shared;

public interface IExchangeStrategy
{
    Task PublishMessage(string message);
}
