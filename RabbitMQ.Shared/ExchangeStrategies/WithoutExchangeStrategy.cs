using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Shared;
namespace RabbitMQ.Shared.ExchangeStrategies;

public class WithoutExchangeStrategy : IExchangeStrategy
{
    public async Task PublishMessage(string? message = null)
    {
        // RabbitMQ kanalını oluşturma
        var channel = await RabbitMqConnectionHelper.CreateChannel();

        // queue oluşturma
        await channel.QueueDeclareAsync(queue: "example-queue", exclusive: false, durable: true);


        int i = 0;
        while (i < 9)
        {
            BasicProperties basicProperties = new() { Persistent = true };

            await channel.BasicPublishAsync(exchange: "", routingKey: "example-queue", mandatory: false, basicProperties: basicProperties, body: Encoding.UTF8.GetBytes($"{i}-{message ?? ""}"));
            i++;
        }
    }
}
