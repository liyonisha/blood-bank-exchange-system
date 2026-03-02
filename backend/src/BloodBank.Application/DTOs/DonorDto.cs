using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class DonorDto
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public BloodType BloodType { get; init; }
    public int Age { get; init; }
    public string Phone { get; init; } = string.Empty;
    public double Weight { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public AvailabilityStatus AvailabilityStatus { get; init; }
    public int TotalDonations { get; init; }
    public int DonorPoints { get; init; }
    public string Badge { get; init; } = string.Empty;
    public DateTime? LastDonationDate { get; init; }
    public DateTime? NextEligibleDate { get; init; }
    public bool IsEligible { get; init; }
    public NotificationChannel PreferredNotificationChannel { get; init; }
    public bool OptedOutOfAlerts { get; init; }
    public DateTime CreatedAt { get; init; }
}
