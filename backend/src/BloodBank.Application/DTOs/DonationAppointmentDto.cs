using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class DonationAppointmentDto
{
    public Guid Id { get; init; }
    public Guid DonorId { get; init; }
    public string DonorName { get; init; } = string.Empty;
    public Guid HospitalId { get; init; }
    public string HospitalName { get; init; } = string.Empty;
    public Guid? BloodRequestId { get; init; }
    public DateTime ScheduledAt { get; init; }
    public AppointmentStatus Status { get; init; }
    public double? HemoglobinLevel { get; init; }
    public string? BloodPressure { get; init; }
    public int? UnitsCollected { get; init; }
    public string? Notes { get; init; }
}
