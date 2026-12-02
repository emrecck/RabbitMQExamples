using System;

namespace RabbitMQ.Shared.ConsumeStrategies;

public class ConsumeStrategyContext
{
    public IConsumeStrategy ConsumeStrategy { get; private set; }

    public void SetConsumeStrategy(IConsumeStrategy consumeStrategy)
    {
        ConsumeStrategy = consumeStrategy;
    }

    public Task ConsumeMessageAsync()
    {
        return ConsumeStrategy.ConsumeMessageAsync();
    }

}
