using RabbitMQ.Client;

Console.WriteLine("Hello RabbitMQ Producer");
Console.WriteLine("Starting producer ..\n");

var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,
    UserName = "admin",
    Password = "admin123"
};

try
{
    using var connection = await factory.CreateConnectionAsync();
    using var channel = await connection.CreateChannelAsync();

    string queueName = "hello_queue";
    await channel.QueueDeclareAsync(
        queue: queueName,
        durable: false,
        exclusive: false,
        autoDelete: false,
        arguments: null
    );

    Console.WriteLine($"Queue '{queueName}' berhasil dideklarasi");
    Console.WriteLine("Ketik pesan yang ingin dikirim (ketik 'exit' untuk keluar):\n");

    while (true)
    {
        Console.Write("Pesan: ");
        string? message = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("Pesan tidak boleh kosong. Silakan coba lagi.");
            continue;
        }

        if (message.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Keluar dari producer.");
            break;
        }

        byte[] body = System.Text.Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: queueName,
            body: body
        );

        Console.WriteLine($"[x] Pesan terkirim: {message}\n");
    }
}catch (Exception ex)
{
    Console.WriteLine($"Terjadi kesalahan: {ex.Message}");
}

Console.WriteLine("\nTekan tombol apapun untuk keluar...");
Console.ReadKey();