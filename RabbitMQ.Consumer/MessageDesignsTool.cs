using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared;
using RabbitMQ.Shared.ConsumeStrategies;
namespace RabbitMQ.Consumer;

public class MessageDesignsTool
{
    private static ConsumeStrategyContext _consumeContext = new();
    public static async Task PointToPointDesign()
    {
        _consumeContext.SetConsumeStrategy(new WithoutExchangeConsumeStrategy());
        await _consumeContext.ConsumeMessageAsync();
    }

    public static async Task PublishSubscribeDesign()
    {
        _consumeContext.SetConsumeStrategy(new FanoutExchangeConsumeStrategy());
        await _consumeContext.ConsumeMessageAsync();
    }

    public static async Task RequestReplyDesign()
    {
        var channel = await RabbitMqConnectionHelper.CreateChannel();

        var requestQueue = "request-reply-design-queue";
        await channel.QueueDeclareAsync(queue: requestQueue, durable: false, exclusive: false, autoDelete: false);

        AsyncEventingBasicConsumer consumer = new(channel);
        await channel.BasicConsumeAsync(queue: requestQueue, autoAck: true, consumer: consumer);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var message = Encoding.UTF8.GetString(ea.Body.Span);
            Console.WriteLine($"Received Message: {message}");

            var replyQueueName = ea.BasicProperties.ReplyTo;
            var correlationId = ea.BasicProperties.CorrelationId;
            System.Console.WriteLine($"Reply Queue: {replyQueueName}, CorrelationId: {correlationId}");


            var replyProperties = new BasicProperties
            {
                CorrelationId = correlationId
            };

            // Console.WriteLine("Type a response message to send producer: ");
            var replyMessage = Encoding.UTF8.GetBytes("Response from consumer");
            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: replyQueueName, basicProperties: replyProperties, body: replyMessage, mandatory: false);
        };

    }
}
