using BloodBank.Application.Helpers;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using BloodBank.Infrastructure.Hubs;
using Microsoft.Extensions.Logging;

namespace BloodBank.Infrastructure.Jobs;

public class InventoryCheckJob
{
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly INotificationService _notificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly BloodHubService _hubService;
    private readonly ILogger<InventoryCheckJob> _logger;

    public InventoryCheckJob(
        IBloodInventoryRepository inventoryRepo,
        IBloodRequestRepository requestRepo,
        IRepository<Hospital> hospitalRepo,
        INotificationService notificationService,
        IUnitOfWork unitOfWork,
        BloodHubService hubService,
        ILogger<InventoryCheckJob> logger)
    {
        _inventoryRepo = inventoryRepo;
        _requestRepo = requestRepo;
        _hospitalRepo = hospitalRepo;
        _notificationService = notificationService;
        _unitOfWork = unitOfWork;
        _hubService = hubService;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Running inventory threshold check...");
        var belowThreshold = await _inventoryRepo.GetBelowThresholdAsync();

        foreach (var inventory in belowThreshold)
        {
            _logger.LogWarning(
                "Below threshold: Hospital {HospitalId}, {BloodType} {ComponentType}: {Units}/{Threshold}",
                inventory.HospitalId, inventory.BloodType, inventory.ComponentType,
                inventory.QuantityUnits, inventory.MinimumThreshold);

            var existingRequest = await _requestRepo.FirstOrDefaultAsync(
                r => r.RequestingHospitalId == inventory.HospitalId
                  && r.BloodType == inventory.BloodType
                  && r.ComponentType == inventory.ComponentType
                  && (r.Status == Domain.Enums.BloodRequestStatus.Pending
                   || r.Status == Domain.Enums.BloodRequestStatus.PartiallyFulfilled));

            if (existingRequest == null)
            {
                var request = BloodRequest.Create(
                    inventory.HospitalId, inventory.BloodType, inventory.ComponentType,
                    inventory.MinimumThreshold - inventory.QuantityUnits,
                    Domain.Enums.PriorityLevel.Urgent);

                await _requestRepo.AddAsync(request);
                await _unitOfWork.SaveChangesAsync();

                // SignalR real-time alert
                await _hubService.SendShortageAlertToRegionAsync(
                    inventory.Hospital?.RegionId.ToString() ?? "all",
                    new
                    {
                        inventory.HospitalId,
                        inventory.BloodType,
                        inventory.ComponentType,
                        inventory.QuantityUnits,
                        inventory.MinimumThreshold
                    });

                // Email low-inventory alert to the hospital contact
                try
                {
                    var hospital = inventory.Hospital
                        ?? await _hospitalRepo.GetByIdAsync(inventory.HospitalId, CancellationToken.None);

                    if (hospital != null && !string.IsNullOrWhiteSpace(hospital.ContactEmail))
                    {
                        var emailBody = NotificationTemplates.LowInventoryAlert(
                            adminName:      "Hospital Administrator",
                            hospitalName:   hospital.Name,
                            bloodType:      inventory.BloodType.ToString(),
                            componentType:  inventory.ComponentType.ToString(),
                            currentUnits:   inventory.QuantityUnits,
                            threshold:      inventory.MinimumThreshold);

                        await _notificationService.SendEmailAsync(
                            hospital.ContactEmail,
                            $"[BloodBank Alert] Low inventory – {inventory.BloodType} {inventory.ComponentType}",
                            emailBody);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send low-inventory email for hospital {HospitalId}",
                        inventory.HospitalId);
                }
            }
        }
    }
}
