using System;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQ.Shared.ConsumeStrategies;

public class FanoutExchangeConsumeStrategy : IConsumeStrategy
{
    public async Task ConsumeMessageAsync()
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();
        await channel.ExchangeDeclareAsync(exchange: "fanout_exchange", type: ExchangeType.Fanout);

        System.Console.WriteLine("Kuyruk adını giriniz");
        var queueName = Console.ReadLine();

        await channel.QueueDeclareAsync(queue: queueName, exclusive: true);

        await channel.QueueBindAsync(queue: queueName,
                                     exchange: "fanout_exchange",
                                     routingKey: string.Empty);

        AsyncEventingBasicConsumer consumer = new(channel);
        await channel.BasicConsumeAsync(queue: queueName,
                                        autoAck: true,
                                        consumer: consumer);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = System.Text.Encoding.UTF8.GetString(body);
            Console.WriteLine($"Received message: {message}");
            //await Task.Yield();
        };


    }
}
