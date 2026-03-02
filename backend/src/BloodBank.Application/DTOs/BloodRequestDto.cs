using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class BloodRequestDto
{
    public Guid Id { get; init; }
    public Guid RequestingHospitalId { get; init; }
    public string HospitalName { get; init; } = string.Empty;
    public BloodType BloodType { get; init; }
    public ComponentType ComponentType { get; init; }
    public int UnitsNeeded { get; init; }
    public int UnitsFulfilled { get; init; }
    public PriorityLevel PriorityLevel { get; init; }
    public BloodRequestStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
