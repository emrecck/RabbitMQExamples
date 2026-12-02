using RabbitMQ.Client;

namespace RabbitMQ.Shared;

public class RabbitMqConnectionHelper
{
    public static async Task<IChannel> CreateChannel()
    {
        // Bağlantı oluşturma
        ConnectionFactory factory = new();
        factory.Uri = new("amqps://galurssz:OVn638Gdlev6jfZWeXAcW6SvlDW_SDyt@cougar.rmq.cloudamqp.com/galurssz");

        // Bağlantıyı Aktifleştirme ve Kanal Açma
        IConnection connection = await factory.CreateConnectionAsync();
        IChannel channel = await connection.CreateChannelAsync();

        return channel;
    }

}
