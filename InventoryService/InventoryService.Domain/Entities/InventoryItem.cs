namespace InventoryService.Domain.Entities;

public class InventoryItem
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int QuantityAvailable { get; set; }
    public int ReservedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public int QuantityOnHand { get; private set; }
    public int QuantityReserved { get; private set; }
    public int ReorderThreshold { get; private set; }

    // Computed available quantity
    public int AvailableQuantity => QuantityOnHand - QuantityReserved;

    public bool IsLowStock => AvailableQuantity <= ReorderThreshold;

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    // Concurrency token to prevent race conditions during parallel checkouts
    public byte[] RowVersion { get; private set; } = [];

    // Parameterless constructor for EF Core
    private InventoryItem() { }

    public InventoryItem(Guid productId, string sku, int initialStock, int reorderThreshold = 5)
    {
        if (initialStock < 0)
            throw new ArgumentException("Initial stock cannot be negative.", nameof(initialStock));

        Id = Guid.NewGuid();
        ProductId = productId;
        Sku = sku;
        QuantityOnHand = initialStock;
        QuantityReserved = 0;
        ReorderThreshold = reorderThreshold;
        CreatedAtUtc = DateTime.UtcNow;
    }

    // --- Domain Behaviors / Business Methods ---

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity to add must be greater than zero.");

        QuantityOnHand += quantity;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReserveStock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity to reserve must be greater than zero.");

        if (AvailableQuantity < quantity)
            throw new InvalidOperationException($"Insufficient stock for SKU {Sku}. Available: {AvailableQuantity}, Requested: {quantity}");

        QuantityReserved += quantity;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReleaseReservation(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity to release must be greater than zero.");

        if (QuantityReserved < quantity)
            throw new InvalidOperationException("Cannot release more stock than currently reserved.");

        QuantityReserved -= quantity;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void CommitReservation(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity to commit must be greater than zero.");

        if (QuantityReserved < quantity)
            throw new InvalidOperationException("Cannot commit more than what was reserved.");

        QuantityReserved -= quantity;
        QuantityOnHand -= quantity;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}