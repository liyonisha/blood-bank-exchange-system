using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public record PublicBloodAvailabilityDto(
    Guid HospitalId,
    string HospitalName,
    string City,
    string RegionName,
    IReadOnlyList<BloodTypeAvailabilityDto> BloodTypes);

public record BloodTypeAvailabilityDto(
    BloodType BloodType,
    ComponentType ComponentType,
    string AvailabilityLevel); // Critical, Low, Adequate, Surplus
