using System;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQ.Shared.ConsumeStrategies;

public class DirectExchaneConsumeStrategy : IConsumeStrategy
{
    public async Task ConsumeMessageAsync()
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();

        await channel.ExchangeDeclareAsync("direct-exchange-example", type: ExchangeType.Direct);

        var queue = await channel.QueueDeclareAsync();

        await channel.QueueBindAsync(queue: queue.QueueName, exchange: "direct-exchange-example", routingKey: "direct-queue-example");

        AsyncEventingBasicConsumer consumer = new(channel);
        await channel.BasicConsumeAsync(queue: queue.QueueName, autoAck: true, consumer: consumer);

        consumer.ReceivedAsync += async (sender, e) =>
        {
            string message = System.Text.Encoding.UTF8.GetString(e.Body.Span);
            Console.WriteLine($"Received message: {System.Text.Encoding.UTF8.GetString(e.Body.Span)}");
        };
    }
}
