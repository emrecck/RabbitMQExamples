using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Shared;

namespace RabbitMQ.Shared.ExchangeStrategies;

public class DirectExchangeStrategy : IExchangeStrategy
{
    public async Task PublishMessage(string message)
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();

        // queue oluşturma
        //await channel.QueueDeclareAsync(queue: "example-queue", exclusive: false, durable: true);

        await channel.ExchangeDeclareAsync(exchange: "direct-exchange-example", type: ExchangeType.Direct);

        while (true)
        {
            System.Console.WriteLine("Enter a message to publish: ");
            string? input = Console.ReadLine();
            byte[] body = Encoding.UTF8.GetBytes(input);

            await channel.BasicPublishAsync(exchange: "direct-exchange-example", routingKey: "direct-queue-example", body: Encoding.UTF8.GetBytes(message));
        }

        Console.ReadLine();

    }
}
