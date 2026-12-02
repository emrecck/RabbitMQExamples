namespace RabbitMQ.Shared;

public class ExchangeStrategyContext
{
    private IExchangeStrategy _exchangeStrategy;
    private IExchangeStrategy ExchangeStrategy
    {
        get => _exchangeStrategy;
        set
        {
            _exchangeStrategy = value ?? throw new ArgumentNullException(nameof(value), "Exchange strategy cannot be null.");
        }
    }

    public Task PublishMessage(string message)
    {
        return ExchangeStrategy.PublishMessage(message);
    }

    public void SetExchangeStrategy(IExchangeStrategy exchangeStrategy)
    {
        ExchangeStrategy = exchangeStrategy;
    }
}
