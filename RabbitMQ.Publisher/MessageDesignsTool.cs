using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared;
using RabbitMQ.Shared.ExchangeStrategies;

namespace RabbitMQ.Publisher;

public class MessageDesignsTool
{
    public static async Task PointToPointDesign()
    {
        var exchangeStrategyContext = new ExchangeStrategyContext();
        exchangeStrategyContext.SetExchangeStrategy(new WithoutExchangeStrategy());
        await exchangeStrategyContext.PublishMessage("Default Exchange kullanarak P2P / Work Queue mesaj tasarımı kullanıldı.");
    }

    public static async Task PublishSubscribeDesign()
    {
        var exchangeStrategyContext = new ExchangeStrategyContext();
        exchangeStrategyContext.SetExchangeStrategy(new FanoutExchangeStrategy());
        await exchangeStrategyContext.PublishMessage("Fanout Exchange kullanarak Publish/Subscribe mesaj tasarımı kullanıldı.");
    }

    public static async Task RequestReplyDesign()
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();

        // Request Qoue declare
        var requestQueue = "request-reply-design-queue";
        await channel.QueueDeclareAsync(queue: requestQueue, durable: false, exclusive: false, autoDelete: false);

        var replyQueue = await channel.QueueDeclareAsync();
        var replyQueueName = replyQueue.QueueName;

        var correlationId = Guid.NewGuid().ToString();

        System.Console.WriteLine($"Reply Queue: {replyQueueName}, CorrelationId: {correlationId}");


        var properties = new BasicProperties
        {
            CorrelationId = correlationId,
            ReplyTo = replyQueueName
        };

        Console.WriteLine("Type a message to send queue: ");
        var messageBody = Encoding.UTF8.GetBytes(Console.ReadLine()!);

        await channel.BasicPublishAsync(exchange: string.Empty, routingKey: requestQueue, basicProperties: properties, body: messageBody, mandatory: false);

        AsyncEventingBasicConsumer consumer = new(channel);
        await channel.BasicConsumeAsync(queue: replyQueueName, autoAck: true, consumer: consumer);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var correlationId = ea.BasicProperties.CorrelationId;
            System.Console.WriteLine($"CorrelationId: {correlationId}");

            if (ea.BasicProperties.CorrelationId != correlationId)
            {
                System.Console.WriteLine("CorrelationId does not match. Ignoring message.");
                return;
            }

            var body = ea.Body.ToArray();
            var response = System.Text.Encoding.UTF8.GetString(body);
            System.Console.WriteLine($"Received response: {response}");
        };

    }
}
