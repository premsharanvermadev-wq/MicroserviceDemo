using MassTransit;
using BuildingBlocks.Common.Events;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Consumers;

public class NotificationConsumer : IConsumer<NotificationEvent>
{
    private readonly ILogger<NotificationConsumer> _logger;

    public NotificationConsumer(ILogger<NotificationConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<NotificationEvent> context)
    {
        var data = context.Message;
        _logger.LogInformation("Sending {Channel} to {Recipient}: {Subject}", data.Channel, data.Recipient, data.Subject);

        // TODO: Call your Email/SMS/Push provider here (SendGrid, Twilio, etc.)

        await Task.CompletedTask;
    }
}