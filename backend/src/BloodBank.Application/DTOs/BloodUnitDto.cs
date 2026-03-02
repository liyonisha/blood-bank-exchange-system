using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class BloodUnitDto
{
    public Guid Id { get; init; }
    public string BagSerialNumber { get; init; } = string.Empty;
    public Guid HospitalId { get; init; }
    public Guid? DonorId { get; init; }
    public BloodType BloodType { get; init; }
    public ComponentType ComponentType { get; init; }
    public DateTime CollectedAt { get; init; }
    public DateTime ExpiresAt { get; init; }
    public BloodUnitStatus Status { get; init; }
    public string? StorageLocation { get; init; }
    public string? Notes { get; init; }
}
