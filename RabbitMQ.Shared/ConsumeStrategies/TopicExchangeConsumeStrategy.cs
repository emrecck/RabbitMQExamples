using System;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQ.Shared.ConsumeStrategies;

public class TopicExchangeConsumeStrategy : IConsumeStrategy
{
    public async Task ConsumeMessageAsync()
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();
        await channel.ExchangeDeclareAsync(exchange: "topic_exchange", type: ExchangeType.Topic);

        var queueName = await channel.QueueDeclareAsync();
        System.Console.WriteLine("Routing key giriniz");
        var routingKey = Console.ReadLine();
        await channel.QueueBindAsync(queue: queueName.QueueName,
                                     exchange: "topic_exchange",
                                     routingKey: routingKey);

        var consumer = new AsyncEventingBasicConsumer(channel);

        await channel.BasicConsumeAsync(queue: queueName.QueueName,
                                        autoAck: true,
                                        consumer: consumer);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = System.Text.Encoding.UTF8.GetString(body);
            System.Console.WriteLine($"Received message: {message}");
            await Task.Yield();
        };
    }
}
