using BloodBank.Domain.Events;
using BloodBank.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BloodBank.Application.EventHandlers;

public class BloodUnitRecalledEventHandler : INotificationHandler<BloodUnitRecalledEvent>
{
    private readonly IBloodUnitRepository _unitRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BloodUnitRecalledEventHandler> _logger;

    public BloodUnitRecalledEventHandler(IBloodUnitRepository unitRepo,
        IUnitOfWork unitOfWork, ILogger<BloodUnitRecalledEventHandler> logger)
    {
        _unitRepo = unitRepo;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(BloodUnitRecalledEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogCritical("Blood unit recalled: UnitId={UnitId}, HospitalId={HospitalId}, DonorId={DonorId}",
            notification.BloodUnitId, notification.HospitalId, notification.DonorId);

        if (notification.DonorId == null) return;

        var cutoff = DateTime.UtcNow.AddDays(-90);
        var donorUnits = await _unitRepo.GetByDonorAsync(notification.DonorId.Value, cancellationToken);
        var unitsToRecall = donorUnits.Where(u =>
            u.Id != notification.BloodUnitId &&
            u.CollectedAt >= cutoff &&
            u.Status == Domain.Enums.BloodUnitStatus.Available).ToList();

        foreach (var unit in unitsToRecall)
        {
            unit.MarkAsRecalled();
            _unitRepo.Update(unit);
        }

        if (unitsToRecall.Any())
            await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
