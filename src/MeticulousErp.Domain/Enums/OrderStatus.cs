namespace MeticulousErp.Domain.Enums;

/// <summary>Fulfilment status of an <see cref="Entities.Order"/>.</summary>
public enum OrderStatus
{
    /// <summary>The order has been created but not yet processed.</summary>
    Pending = 0,

    /// <summary>The order is being prepared for shipment.</summary>
    Processing = 1,

    /// <summary>The order has been dispatched.</summary>
    Shipped = 2,

    /// <summary>The order has been received by the customer.</summary>
    Delivered = 3,

    /// <summary>The order has been cancelled.</summary>
    Cancelled = 4
}
