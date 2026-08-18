namespace DeliveryService.Domain.Entities;

public enum DeliveryStatus
{
    Pending = 0,
    Assigned = 1,
    InTransit = 2,
    Delivered = 3,
    Failed = 4,
    Cancelled = 5
}

public class Delivery
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public string TrackingNumber { get; private set; } = string.Empty;
    public string Carrier { get; private set; } = string.Empty;
    public DeliveryStatus Status { get; private set; }

    // Delivery Address
    public string RecipientName { get; private set; } = string.Empty;
    public string RecipientPhone { get; private set; } = string.Empty;
    public string StreetAddress { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;

    // Timestamps
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? EstimatedDeliveryUtc { get; private set; }
    public DateTime? ActualDeliveryUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    // Concurrency Token
    public byte[] RowVersion { get; private set; } = [];

    // Parameterless constructor for EF Core
    private Delivery() { }

    public Delivery(
        Guid orderId,
        string trackingNumber,
        string carrier,
        string recipientName,
        string recipientPhone,
        string streetAddress,
        string city,
        string state,
        string postalCode,
        string country,
        DateTime? estimatedDeliveryUtc = null)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        TrackingNumber = trackingNumber;
        Carrier = carrier;
        RecipientName = recipientName;
        RecipientPhone = recipientPhone;
        StreetAddress = streetAddress;
        City = city;
        State = state;
        PostalCode = postalCode;
        Country = country;
        Status = DeliveryStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
        EstimatedDeliveryUtc = estimatedDeliveryUtc;
    }

    // --- Domain Behaviors ---

    public void MarkInTransit()
    {
        if (Status == DeliveryStatus.Cancelled || Status == DeliveryStatus.Delivered)
            throw new InvalidOperationException($"Cannot transition status from {Status} to InTransit.");

        Status = DeliveryStatus.InTransit;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkDelivered()
    {
        if (Status != DeliveryStatus.InTransit)
            throw new InvalidOperationException("Delivery must be in transit before marking as delivered.");

        Status = DeliveryStatus.Delivered;
        ActualDeliveryUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkFailed(string reason)
    {
        Status = DeliveryStatus.Failed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void CancelDelivery()
    {
        if (Status == DeliveryStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel an already delivered shipment.");

        Status = DeliveryStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}