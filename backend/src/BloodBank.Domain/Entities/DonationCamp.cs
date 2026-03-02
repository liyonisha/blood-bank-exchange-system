using BloodBank.Domain.Common;

namespace BloodBank.Domain.Entities;

public class DonationCamp : BaseEntity
{
    public Guid HospitalId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public DateTime EventDate { get; private set; }
    public int TargetUnits { get; private set; }
    public int CollectedUnits { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Hospital? Hospital { get; private set; }

    private readonly List<CampRegistration> _registrations = new();
    public IReadOnlyCollection<CampRegistration> Registrations => _registrations.AsReadOnly();

    private DonationCamp() { }

    public static DonationCamp Create(Guid hospitalId, string title, string location,
        double latitude, double longitude, DateTime eventDate, int targetUnits)
    {
        return new DonationCamp
        {
            HospitalId = hospitalId,
            Title = title,
            Location = location,
            Latitude = latitude,
            Longitude = longitude,
            EventDate = eventDate,
            TargetUnits = targetUnits
        };
    }

    public void AddCollectedUnits(int units) { CollectedUnits += units; SetUpdated(); }
    public void Deactivate() { IsActive = false; SetUpdated(); }
}
