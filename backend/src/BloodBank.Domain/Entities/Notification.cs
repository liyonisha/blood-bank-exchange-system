using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class Notification : BaseEntity
{
    public string? RecipientUserId { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public NotificationStatus Status { get; private set; } = NotificationStatus.Pending;
    public DateTime? SentAt { get; private set; }
    public string? Error { get; private set; }

    private Notification() { }

    public static Notification Create(string? recipientUserId, NotificationChannel channel,
        string subject, string body)
    {
        return new Notification
        {
            RecipientUserId = recipientUserId,
            Channel = channel,
            Subject = subject,
            Body = body
        };
    }

    public void MarkSent()
    {
        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
    }

    public void MarkFailed(string error)
    {
        Status = NotificationStatus.Failed;
        Error = error;
    }
}
