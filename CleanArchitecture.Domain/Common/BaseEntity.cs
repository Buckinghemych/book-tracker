namespace CleanArchitecture.Domain.Common;

public abstract class BaseEntity
{
    public int Id { get; protected set; }
    public DateTime RecordCreatedAtUtc { get; protected set; }
    public DateTime RecordUpdatedAtUtc { get; protected set; }
}
