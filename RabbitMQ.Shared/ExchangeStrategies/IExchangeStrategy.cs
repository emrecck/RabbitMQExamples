using System;

namespace RabbitMQ.Shared.ExchangeStrategies;

public interface IExchangeStrategy
{
    // Task PublishMessage();
    Task PublishMessage(string? message = null);
}
