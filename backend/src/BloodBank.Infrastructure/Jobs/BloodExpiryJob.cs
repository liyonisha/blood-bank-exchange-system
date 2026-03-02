using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BloodBank.Infrastructure.Jobs;

public class BloodExpiryJob
{
    private readonly IBloodUnitRepository _unitRepo;
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BloodExpiryJob> _logger;

    public BloodExpiryJob(IBloodUnitRepository unitRepo, IBloodInventoryRepository inventoryRepo,
        IUnitOfWork unitOfWork, ILogger<BloodExpiryJob> logger)
    {
        _unitRepo = unitRepo;
        _inventoryRepo = inventoryRepo;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Running blood expiry job...");

        var allAvailable = await _unitRepo.GetByHospitalAsync(Guid.Empty, BloodUnitStatus.Available);
        var expiredUnits = (await _unitRepo.GetExpiringUnitsAsync(0))
            .Where(u => u.IsExpired()).ToList();

        foreach (var unit in expiredUnits)
        {
            unit.UpdateStatus(BloodUnitStatus.Discarded);
            _unitRepo.Update(unit);

            var inventory = await _inventoryRepo.GetByHospitalAndTypeAsync(
                unit.HospitalId, unit.BloodType, unit.ComponentType);
            if (inventory != null)
            {
                inventory.DeductUnits(1);
                _inventoryRepo.Update(inventory);
            }

            _logger.LogWarning("Blood unit {UnitId} ({Serial}) expired and discarded.",
                unit.Id, unit.BagSerialNumber);
        }

        if (expiredUnits.Any())
            await _unitOfWork.SaveChangesAsync();
    }
}
