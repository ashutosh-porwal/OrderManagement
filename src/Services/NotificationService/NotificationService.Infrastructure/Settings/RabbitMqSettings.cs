namespace NotificationService.Infrastructure.Settings;

public class RabbitMqSettings
{
    public const string SectionName = "RabbitMQ";
    public string Host { get; init; } = "localhost";
    public string User { get; init; } = "guest";
    public string Password { get; init; } = "guest";
}
