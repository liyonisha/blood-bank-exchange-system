using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class DonorAlertDto
{
    public Guid Id { get; init; }
    public Guid BloodRequestId { get; init; }
    public string HospitalName { get; init; } = string.Empty;
    public BloodType BloodType { get; init; }
    public ComponentType ComponentType { get; init; }
    public PriorityLevel PriorityLevel { get; init; }
    public DateTime SentAt { get; init; }
    public NotificationChannel Channel { get; init; }
    public AlertResponse Response { get; init; }
    public DateTime? RespondedAt { get; init; }
}
