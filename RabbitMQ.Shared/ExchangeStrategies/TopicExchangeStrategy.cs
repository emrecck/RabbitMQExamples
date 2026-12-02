using System;
using RabbitMQ.Client;

namespace RabbitMQ.Shared.ExchangeStrategies;

public class TopicExchangeStrategy : IExchangeStrategy
{
    public async Task PublishMessage(string? message = null)
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();
        await channel.ExchangeDeclareAsync(exchange: "topic_exchange", type: ExchangeType.Topic);


        int i = 0;
        while (i < 50)
        {
            System.Console.WriteLine("Routing key giriniz");
            var routingKey = Console.ReadLine();
            var body = System.Text.Encoding.UTF8.GetBytes(message ?? string.Empty);
            await channel.BasicPublishAsync(exchange: "topic_exchange",
                                            routingKey: routingKey,
                                            body: body);

            i++;
        }
    }
}
