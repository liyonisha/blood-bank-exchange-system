using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class BloodInventoryDto
{
    public Guid Id { get; init; }
    public Guid HospitalId { get; init; }
    public string HospitalName { get; init; } = string.Empty;
    public BloodType BloodType { get; init; }
    public ComponentType ComponentType { get; init; }
    public int QuantityUnits { get; init; }
    public int MinimumThreshold { get; init; }
    public bool IsBelowThreshold { get; init; }
    public DateTime LastUpdated { get; init; }
}
