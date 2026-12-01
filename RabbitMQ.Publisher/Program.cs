using System.Text;
using RabbitMQ.Client;

// Bağlantı oluşturma
ConnectionFactory factory = new();
factory.Uri = new("amqps://galurssz:OVn638Gdlev6jfZWeXAcW6SvlDW_SDyt@cougar.rmq.cloudamqp.com/galurssz");

// Bağlantıyı Aktifleştirme ve Kanal Açma
using IConnection connection = await factory.CreateConnectionAsync();
using IChannel channel = await connection.CreateChannelAsync();

// queue oluşturma
await channel.QueueDeclareAsync(queue: "example-queue", exclusive: false);

// Kuyruğa mesaj gönderme
byte[] message = Encoding.UTF8.GetBytes("Hello, World!");
await channel.BasicPublishAsync(exchange: "", routingKey: "example-queue", body: message);

Console.Read();