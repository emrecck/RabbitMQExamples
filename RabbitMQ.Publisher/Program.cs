using RabbitMQ.Shared;
using RabbitMQ.Shared.ExchangeStrategies;


var exchangeStrategyContext = new ExchangeStrategyContext();
exchangeStrategyContext.SetExchangeStrategy(new DirectExchangeStrategy());
await exchangeStrategyContext.PublishMessage("Hello, RabbitMQ!");

Console.Read();