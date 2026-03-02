using BloodBank.Domain.Common;

namespace BloodBank.Domain.Entities;

public class AuditLog : BaseEntity
{
    public string? UserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityName { get; private set; } = string.Empty;
    public Guid EntityId { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public DateTime Timestamp { get; private set; } = DateTime.UtcNow;
    public string? IpAddress { get; private set; }

    private AuditLog() { }

    public static AuditLog Create(string? userId, string action, string entityName,
        Guid entityId, string? oldValues, string? newValues, string? ipAddress)
    {
        return new AuditLog
        {
            UserId = userId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            OldValues = oldValues,
            NewValues = newValues,
            IpAddress = ipAddress
        };
    }
}
