using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQ.Shared.ExchangeStrategies;

public class HeaderExchangeStrategy : IExchangeStrategy
{
    public async Task PublishMessage(string? message = null)
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();

        await channel.ExchangeDeclareAsync(exchange: "header_exchange", type: ExchangeType.Headers);


        int i = 0;
        while (i < 100)
        {
            System.Console.WriteLine("Please enter a header value: ");
            var headerValue = System.Console.ReadLine();

            AsyncEventingBasicConsumer consumer = new(channel);

            var properties = new BasicProperties
            {
                Headers = new Dictionary<string, object?>
                {
                    { "header_key", headerValue}
                }
            };

            byte[] body = System.Text.Encoding.UTF8.GetBytes($"Message {i}");

            await channel.BasicPublishAsync(exchange: "header_exchange", routingKey: string.Empty, body: body, basicProperties: properties, mandatory: true);
            i++;
        }
    }
}
