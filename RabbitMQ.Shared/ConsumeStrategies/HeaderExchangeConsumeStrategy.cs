using System;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQ.Shared.ConsumeStrategies;

public class HeaderExchangeConsumeStrategy : IConsumeStrategy
{
    public async Task ConsumeMessageAsync()
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();

        await channel.ExchangeDeclareAsync(exchange: "header_exchange", type: ExchangeType.Headers);

        System.Console.WriteLine("Lütfen header value girin: ");
        var headerValue = Console.ReadLine();

        var queueName = await channel.QueueDeclareAsync();
        await channel.QueueBindAsync(queue: queueName.QueueName,
         exchange: "header_exchange",
         routingKey: string.Empty,
         new Dictionary<string, object?> { { "x-match", "all" }, { "header_key", headerValue } });

        var consumer = new AsyncEventingBasicConsumer(channel);

        await channel.BasicConsumeAsync(queue: queueName.QueueName, autoAck: true, consumer: consumer);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            var message = System.Text.Encoding.UTF8.GetString(ea.Body.ToArray());
            Console.WriteLine($"Received message: {message}");
            await Task.Yield();
        };

    }
}
