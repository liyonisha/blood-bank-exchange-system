using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class BloodTransferDto
{
    public Guid Id { get; init; }
    public Guid FromHospitalId { get; init; }
    public string FromHospitalName { get; init; } = string.Empty;
    public Guid ToHospitalId { get; init; }
    public string ToHospitalName { get; init; } = string.Empty;
    public BloodType BloodType { get; init; }
    public ComponentType ComponentType { get; init; }
    public int UnitsTransferred { get; init; }
    public DateTime TransferredAt { get; init; }
    public bool CrossMatchConfirmed { get; init; }
    public string? Notes { get; init; }
}
