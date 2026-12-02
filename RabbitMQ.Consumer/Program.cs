using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared;
using RabbitMQ.Shared.ConsumeStrategies;

var consumeContext = new ConsumeStrategyContext();
consumeContext.SetConsumeStrategy(new HeaderExchangeConsumeStrategy());
await consumeContext.ConsumeMessageAsync();

Console.Read();



