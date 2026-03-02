using BloodBank.Domain.Common;

namespace BloodBank.Domain.Entities;

public class Hospital : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public Guid RegionId { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string ContactEmail { get; private set; } = string.Empty;
    public string ContactPhone { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    public Region? Region { get; private set; }

    private readonly List<BloodInventory> _inventory = new();
    public IReadOnlyCollection<BloodInventory> Inventory => _inventory.AsReadOnly();

    private readonly List<BloodRequest> _bloodRequests = new();
    public IReadOnlyCollection<BloodRequest> BloodRequests => _bloodRequests.AsReadOnly();

    private Hospital() { }

    public static Hospital Create(string name, string address, string city, Guid regionId,
        double latitude, double longitude, string contactEmail, string contactPhone)
    {
        return new Hospital
        {
            Name = name,
            Address = address,
            City = city,
            RegionId = regionId,
            Latitude = latitude,
            Longitude = longitude,
            ContactEmail = contactEmail,
            ContactPhone = contactPhone
        };
    }

    public void Update(string name, string address, string city, Guid regionId,
        double latitude, double longitude, string contactEmail, string contactPhone)
    {
        Name = name;
        Address = address;
        City = city;
        RegionId = regionId;
        Latitude = latitude;
        Longitude = longitude;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        SetUpdated();
    }

    public void Deactivate() { IsActive = false; SetUpdated(); }
    public void Activate() { IsActive = true; SetUpdated(); }
}
