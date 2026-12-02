using System;
using System.Text;
using RabbitMQ.Client.Events;
namespace RabbitMQ.Shared.ConsumeStrategies;

public class WithoutExchangeConsumeStrategy : IConsumeStrategy
{
    public async Task ConsumeMessageAsync()
    {
        // var channel = await RabbitMqConnectionHelper.CreateChannel();

        // // Kuyruk oluşturma
        // await channel.QueueDeclareAsync(queue: "example-queue", exclusive: false, durable: true, autoDelete: false);

        // // Fair dispatch: Her tüketiciye bir seferde yalnızca bir mesaj gönderilir. Consumerlara eşit yük dağılımı sağlar.
        // await channel.BasicQosAsync(0, 1, false);

        // // Kuyruktan mesaj okuma
        // AsyncEventingBasicConsumer consumer = new(channel);
        // await channel.BasicConsumeAsync(queue: "example-queue", autoAck: false, consumer: consumer);
        // consumer.ReceivedAsync += async (sender, e) =>
        // {
        //     // Kuyruğa gelen mesajın işlendiği yerdir
        //     // e.body: Kuyruktaki mesajın verisini bütüsel olarak getirecektir.
        //     // e.body.Span veya e.Body.ToArray() : Kuyruktaki mesajın byte verisini getirecektir.

        //     Console.WriteLine(Encoding.UTF8.GetString(e.Body.Span));

        //     // throw new MessageProcessingException("Error processing message");
        //     await channel.BasicAckAsync(deliveryTag: e.DeliveryTag, multiple: false);

        //     // Kuyruktan mesaj almayı durdurmak için BasicCancelAsync kullanılabilir.
        //     // await channel.BasicCancelAsync(consumerTag);

        //     // Hata durumunda mesajı reddetmek için BasicNackAsync kullanılabilir.
        //     // await channel.BasicNackAsync(deliveryTag: e.DeliveryTag, multiple: false, requeue: true);

        //     // Belirli bir mesajı reddetmek için BasicRejectAsync kullanılabilir.
        //     // await channel.BasicRejectAsync(deliveryTag: 3, requeue: true);
        // };
    }
}
