namespace MeticulousErp.Domain.Enums;

/// <summary>Lifecycle status of a <see cref="Entities.Customer"/>.</summary>
public enum CustomerStatus
{
    /// <summary>A potential customer that has not yet placed an order.</summary>
    Prospect = 0,

    /// <summary>An active, trading customer.</summary>
    Active = 1,

    /// <summary>A customer that is no longer trading.</summary>
    Inactive = 2
}
