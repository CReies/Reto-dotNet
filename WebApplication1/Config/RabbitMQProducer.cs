namespace WebApplication1.Config;

using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

public class RabbitMqOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? VirtualHost { get; set; }
    public string? Protocol { get; set; }
    public string? ExchangeName { get; set; }
    public string? RoutingKey { get; set; }
    public string? QueueName { get; set; }
}

public class RabbitMqProducer
{
    private readonly ConnectionFactory _factory;
    private readonly string _queue;

    public RabbitMqProducer(IOptions<RabbitMqOptions> options)
    {
        var cfg = options.Value;
        _queue = cfg.QueueName ?? "test-queue";

        _factory = new ConnectionFactory
        {
            HostName = cfg.Host,
            Port = cfg.Port,
            UserName = cfg.Username,
            Password = cfg.Password,
            VirtualHost = cfg.VirtualHost ?? "/",
            ClientProvidedName = "WebApplication1",
            Ssl = cfg.Protocol == "AMQPS" ? new SslOption { Enabled = true } : null
        };
    }

    public async Task SendMessageAsync(string message, CancellationToken ct = default)
    {
        await using var connection = await _factory.CreateConnectionAsync(ct);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: ct);

        await channel.QueueDeclareAsync(
            queue: _queue,
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: ct);

        var body = Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: _queue,
            body: body,
            cancellationToken: ct);
    }
}
