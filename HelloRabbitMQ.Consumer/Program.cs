using RabbitMQ.Client;
using RabbitMQ.Client.Events;

Console.WriteLine("Hello RabbitMQ Consumer");
Console.WriteLine("Starting consumer ..\n");

var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,
    UserName = "admin",
    Password = "admin123"
};

try
{
    await using var connection = await factory.CreateConnectionAsync();
    await using var channel = await connection.CreateChannelAsync();

    string queueName = "hello_queue";
    await channel.QueueDeclareAsync(
        queue: queueName,
        durable: false,
        exclusive: false,
        autoDelete: false,
        arguments: null
    );

    Console.WriteLine($"Queue '{queueName}' berhasil dideklarasi");
    Console.WriteLine("Menunggu pesan... (tekan Ctrl+C untuk keluar)\n");

    var consumer = new AsyncEventingBasicConsumer(channel);

    consumer.ReceivedAsync += async (model, ea) =>
    {
        var body = ea.Body.ToArray();
        var message = System.Text.Encoding.UTF8.GetString(body);
        Console.WriteLine($"[x] Pesan diterima: {message}");
    };

    await channel.BasicConsumeAsync(
        queue: queueName,
        autoAck: true,
        consumer: consumer
    );

    Console.WriteLine("Consumer akktif dan siap menerima pesan.");
    Console.WriteLine("Tekan [Enter] untuk menghentikan consumer...");
    Console.ReadLine();
}
catch (Exception ex)
{
    Console.WriteLine($"Terjadi kesalahan: {ex.Message}");
}

Console.WriteLine("\nTekan tombol apapun untuk keluar...");
Console.ReadKey();