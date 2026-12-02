using System;

namespace RabbitMQ.Shared.ConsumeStrategies;

public interface IConsumeStrategy
{
    Task ConsumeMessageAsync();
}
