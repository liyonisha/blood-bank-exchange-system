using BloodBank.Application.DTOs;
using BloodBank.Domain.Enums;
using MediatR;

namespace BloodBank.Application.Features.BloodInventory.Commands;

public record UpdateInventoryCommand(
    Guid HospitalId,
    BloodType BloodType,
    ComponentType ComponentType,
    int UnitsToAdd,
    int? NewThreshold = null) : IRequest<BloodInventoryDto>;

public record AddBloodUnitCommand(
    string BagSerialNumber,
    Guid HospitalId,
    Guid? DonorId,
    BloodType BloodType,
    ComponentType ComponentType,
    DateTime CollectedAt,
    string? StorageLocation = null,
    string? Notes = null) : IRequest<BloodUnitDto>;

public record UpdateBloodUnitStatusCommand(
    Guid UnitId,
    BloodUnitStatus NewStatus) : IRequest<BloodUnitDto>;
