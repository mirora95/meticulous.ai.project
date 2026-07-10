namespace MeticulousErp.Domain.Common;

/// <summary>
/// Base type for all persisted entities. Provides an identity and audit timestamps.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>Gets or sets the primary key.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the UTC timestamp at which the entity was created.</summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>Gets or sets the UTC timestamp at which the entity was last modified, if ever.</summary>
    public DateTime? UpdatedAtUtc { get; set; }
}
