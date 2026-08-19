using MassTransit;
using BuildingBlocks.Common.Events;

public class CreateOrderCommandHandler
{
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateOrderCommandHandler(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task Handle()
    {
        // 1. Save order to DB...

        // 2. Publish event to RabbitMQ
        await _publishEndpoint.Publish<NotificationEvent>(new NotificationEvent
        {
            Recipient = "customer@example.com",
            Channel = "Email",
            Subject = "Order Placed Successfully",
            MessageBody = "Your order #1001 has been placed!"
        });
    }
}