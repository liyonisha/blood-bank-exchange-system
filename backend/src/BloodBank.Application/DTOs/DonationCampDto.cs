namespace BloodBank.Application.DTOs;

public class DonationCampDto
{
    public Guid Id { get; init; }
    public Guid HospitalId { get; init; }
    public string HospitalName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public DateTime EventDate { get; init; }
    public int TargetUnits { get; init; }
    public int CollectedUnits { get; init; }
    public bool IsActive { get; init; }
    public int RegistrationCount { get; init; }
}
