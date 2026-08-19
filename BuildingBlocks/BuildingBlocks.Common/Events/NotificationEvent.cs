namespace BuildingBlocks.Common.Events;

public record NotificationEvent
{
    public Guid CorrelationId { get; init; } = Guid.NewGuid();
    public string Recipient { get; init; } = string.Empty; // Email or Phone number
    public string Channel { get; init; } = "Email";        // Email, SMS, Push
    public string Subject { get; init; } = string.Empty;
    public string MessageBody { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}