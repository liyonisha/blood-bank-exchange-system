using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class Donor : BaseEntity
{
    public string UserId { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public BloodType BloodType { get; private set; }
    public DateTime DateOfBirth { get; private set; }
    public double Weight { get; private set; }
    public string Phone { get; private set; } = string.Empty;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public bool IsAnonymous { get; private set; }
    public AvailabilityStatus AvailabilityStatus { get; private set; } = AvailabilityStatus.Available;
    public DateTime? LastDonationDate { get; private set; }
    public DateTime? NextEligibleDate { get; private set; }
    public int TotalDonations { get; private set; }
    public int DonorPoints { get; private set; }
    public NotificationChannel PreferredNotificationChannel { get; private set; } = NotificationChannel.Email;
    public bool OptedOutOfAlerts { get; private set; }
    public int TotalAlertsSent { get; private set; }
    public int TotalAlertsAccepted { get; private set; }

    public double ResponseRate => TotalAlertsSent == 0 ? 0 : (double)TotalAlertsAccepted / TotalAlertsSent;
    public int Age => (int)((DateTime.UtcNow - DateOfBirth).TotalDays / 365.25);
    public bool IsEligible => AvailabilityStatus == AvailabilityStatus.Available
                              && Age >= 18 && Age <= 65
                              && Weight >= 50
                              && (NextEligibleDate == null || DateTime.UtcNow >= NextEligibleDate);

    private Donor() { }

    public static Donor Create(string userId, string fullName, BloodType bloodType,
        DateTime dateOfBirth, double weight, string phone,
        double latitude, double longitude, bool isAnonymous = false)
    {
        return new Donor
        {
            UserId = userId,
            FullName = fullName,
            BloodType = bloodType,
            DateOfBirth = dateOfBirth,
            Weight = weight,
            Phone = phone,
            Latitude = latitude,
            Longitude = longitude,
            IsAnonymous = isAnonymous
        };
    }

    public void RecordDonation(ComponentType componentType, int units)
    {
        TotalDonations++;
        DonorPoints += 10;
        LastDonationDate = DateTime.UtcNow;
        AvailabilityStatus = AvailabilityStatus.OnCooldown;

        NextEligibleDate = componentType == ComponentType.Platelets
            ? DateTime.UtcNow.AddDays(7)
            : DateTime.UtcNow.AddDays(56);

        SetUpdated();
    }

    public void RecordAlertSent() { TotalAlertsSent++; SetUpdated(); }
    public void RecordAlertAccepted() { TotalAlertsAccepted++; SetUpdated(); }

    public void UpdateLocation(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
        SetUpdated();
    }

    public void UpdateProfile(string fullName, double weight, string phone,
        NotificationChannel channel, bool optedOut)
    {
        FullName = fullName;
        Weight = weight;
        Phone = phone;
        PreferredNotificationChannel = channel;
        OptedOutOfAlerts = optedOut;
        SetUpdated();
    }

    public void SetAvailability(AvailabilityStatus status)
    {
        AvailabilityStatus = status;
        SetUpdated();
    }

    public string GetBadge() => TotalDonations switch
    {
        >= 25 => "Legend",
        >= 10 => "Lifesaver",
        >= 5 => "Regular",
        >= 1 => "First Drop",
        _ => "None"
    };
}
