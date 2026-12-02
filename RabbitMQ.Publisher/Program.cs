using RabbitMQ.Shared.ExchangeStrategies;


var exchangeStrategyContext = new ExchangeStrategyContext();
exchangeStrategyContext.SetExchangeStrategy(new HeaderExchangeStrategy());
await exchangeStrategyContext.PublishMessage();

Console.Read();