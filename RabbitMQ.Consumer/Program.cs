using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

ConnectionFactory factory = new();
factory.Uri = new Uri("amqps://galurssz:OVn638Gdlev6jfZWeXAcW6SvlDW_SDyt@cougar.rmq.cloudamqp.com/galurssz");

//Bağlantıyı aktifleştirme ve kanal açma
using IConnection connection = await factory.CreateConnectionAsync();
using IChannel channel = await connection.CreateChannelAsync();

// Kuyruk oluşturma
await channel.QueueDeclareAsync(queue: "example-queue", exclusive: false);

// Kuyruktan mesaj okuma
AsyncEventingBasicConsumer consumer = new(channel);
await channel.BasicConsumeAsync(queue: "example-queue", autoAck: false, consumer: consumer);
consumer.ReceivedAsync += async (sender, e) =>
{
    // Kuyruğa gelen mesajın işlendiği yerdir
    // e.body: Kuyruktaki mesajın verisini bütüsel olarak getirecektir.
    // e.body.Span veya e.Body.ToArray() : Kuyruktaki mesajın byte verisini getirecektir.

    Console.WriteLine(Encoding.UTF8.GetString(e.Body.Span));
};

Console.Read();