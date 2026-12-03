using System;
using System.Threading.Tasks;
using RabbitMQ.Client;

namespace RabbitMQ.Shared.ExchangeStrategies;

public class FanoutExchangeStrategy : IExchangeStrategy
{
    public async Task PublishMessage(string? message = null)
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();
        await channel.ExchangeDeclareAsync(exchange: "fanout_exchange", type: ExchangeType.Fanout);

        System.Console.WriteLine(message);

        int i = 0;
        while (i < 50)
        {
            var body = System.Text.Encoding.UTF8.GetBytes($"Merhaba {i}");
            await channel.BasicPublishAsync(exchange: "fanout_exchange",
                                            routingKey: string.Empty,
                                            body: body);
            i++;
            Task.Delay(200); // Optional: add a delay between messages
        }
    }
}
