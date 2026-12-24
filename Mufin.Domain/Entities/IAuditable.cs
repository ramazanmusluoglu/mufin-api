namespace Mufin.Domain.Entities
{
    public interface IAuditable
    {
        DateTimeOffset CreatedAtUtc { get; }
        DateTimeOffset? UpdatedAtUtc { get; }
    }
}
