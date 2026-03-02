using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Interfaces;

public interface INotificationService
{
    Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
    Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
    Task SendPushAsync(string userId, string title, string body, CancellationToken cancellationToken = default);
    Task SendAsync(string? userId, string recipientContact, NotificationChannel channel,
        string subject, string body, CancellationToken cancellationToken = default);
}
