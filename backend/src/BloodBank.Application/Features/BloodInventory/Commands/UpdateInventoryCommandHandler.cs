using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using DomainInventory = BloodBank.Domain.Entities.BloodInventory;

namespace BloodBank.Application.Features.BloodInventory.Commands;

public class UpdateInventoryCommandHandler : IRequestHandler<UpdateInventoryCommand, BloodInventoryDto>
{
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateInventoryCommandHandler> _logger;

    public UpdateInventoryCommandHandler(IBloodInventoryRepository inventoryRepo,
        IRepository<Hospital> hospitalRepo, IUnitOfWork unitOfWork,
        IMapper mapper, ILogger<UpdateInventoryCommandHandler> logger)
    {
        _inventoryRepo = inventoryRepo;
        _hospitalRepo = hospitalRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<BloodInventoryDto> Handle(UpdateInventoryCommand request, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalRepo.GetByIdAsync(request.HospitalId, cancellationToken)
            ?? throw new NotFoundException(nameof(Hospital), request.HospitalId);

        var inventory = await _inventoryRepo.GetByHospitalAndTypeAsync(
            request.HospitalId, request.BloodType, request.ComponentType, cancellationToken);

        if (inventory == null)
        {
            inventory = DomainInventory.Create(request.HospitalId, request.BloodType,
                request.ComponentType, request.NewThreshold ?? 10);
            await _inventoryRepo.AddAsync(inventory, cancellationToken);
        }

        if (request.UnitsToAdd > 0)
            inventory.AddUnits(request.UnitsToAdd);

        if (request.NewThreshold.HasValue)
            inventory.UpdateThreshold(request.NewThreshold.Value);

        _inventoryRepo.Update(inventory);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Inventory updated for hospital {HospitalId}: {BloodType} {ComponentType} +{Units}",
            request.HospitalId, request.BloodType, request.ComponentType, request.UnitsToAdd);

        var dto = _mapper.Map<BloodInventoryDto>(inventory);
        return new BloodInventoryDto
        {
            Id = dto.Id,
            HospitalId = dto.HospitalId,
            HospitalName = hospital.Name,
            BloodType = dto.BloodType,
            ComponentType = dto.ComponentType,
            QuantityUnits = dto.QuantityUnits,
            MinimumThreshold = dto.MinimumThreshold,
            IsBelowThreshold = dto.IsBelowThreshold,
            LastUpdated = dto.LastUpdated,
        };
    }
}

public class AddBloodUnitCommandHandler : IRequestHandler<AddBloodUnitCommand, BloodUnitDto>
{
    private readonly IBloodUnitRepository _unitRepo;
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AddBloodUnitCommandHandler(IBloodUnitRepository unitRepo,
        IBloodInventoryRepository inventoryRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitRepo = unitRepo;
        _inventoryRepo = inventoryRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BloodUnitDto> Handle(AddBloodUnitCommand request, CancellationToken cancellationToken)
    {
        var bloodUnit = BloodUnit.Create(request.BagSerialNumber, request.HospitalId,
            request.DonorId, request.BloodType, request.ComponentType,
            request.CollectedAt, request.StorageLocation, request.Notes);

        await _unitRepo.AddAsync(bloodUnit, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BloodUnitDto>(bloodUnit);
    }
}

public class UpdateBloodUnitStatusCommandHandler : IRequestHandler<UpdateBloodUnitStatusCommand, BloodUnitDto>
{
    private readonly IBloodUnitRepository _unitRepo;
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateBloodUnitStatusCommandHandler(IBloodUnitRepository unitRepo,
        IBloodInventoryRepository inventoryRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitRepo = unitRepo;
        _inventoryRepo = inventoryRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BloodUnitDto> Handle(UpdateBloodUnitStatusCommand request, CancellationToken cancellationToken)
    {
        var unit = await _unitRepo.GetByIdAsync(request.UnitId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodUnit), request.UnitId);

        var wasAvailable = unit.Status == Domain.Enums.BloodUnitStatus.Available;
        unit.UpdateStatus(request.NewStatus);
        _unitRepo.Update(unit);

        if (request.NewStatus == Domain.Enums.BloodUnitStatus.Available
            && unit.Status != Domain.Enums.BloodUnitStatus.Available)
        {
            var inventory = await _inventoryRepo.GetByHospitalAndTypeAsync(
                unit.HospitalId, unit.BloodType, unit.ComponentType, cancellationToken);
            inventory?.AddUnits(1);
            if (inventory != null) _inventoryRepo.Update(inventory);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<BloodUnitDto>(unit);
    }
}
