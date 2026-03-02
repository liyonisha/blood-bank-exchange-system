using BloodBank.Domain.Entities;
using BloodBank.Domain.Events;
using BloodBank.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BloodBank.Application.EventHandlers;

public class BloodShortageDetectedEventHandler : INotificationHandler<BloodShortageDetectedEvent>
{
    private readonly IDonorRepository _donorRepo;
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IRepository<DonorAlert> _alertRepo;
    private readonly IRepository<BloodRequest> _requestRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BloodShortageDetectedEventHandler> _logger;

    public BloodShortageDetectedEventHandler(IDonorRepository donorRepo,
        IRepository<Hospital> hospitalRepo, IRepository<DonorAlert> alertRepo,
        IRepository<BloodRequest> requestRepo, IUnitOfWork unitOfWork,
        ILogger<BloodShortageDetectedEventHandler> logger)
    {
        _donorRepo = donorRepo;
        _hospitalRepo = hospitalRepo;
        _alertRepo = alertRepo;
        _requestRepo = requestRepo;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(BloodShortageDetectedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogWarning("Blood shortage detected at hospital {HospitalId}: {BloodType} {ComponentType}. Current: {Current}, Threshold: {Threshold}",
            notification.HospitalId, notification.BloodType, notification.ComponentType,
            notification.CurrentUnits, notification.Threshold);

        var hospital = await _hospitalRepo.GetByIdAsync(notification.HospitalId, cancellationToken);
        if (hospital == null) return;

        var existingRequest = await _requestRepo.FirstOrDefaultAsync(
            r => r.RequestingHospitalId == notification.HospitalId
              && r.BloodType == notification.BloodType
              && r.ComponentType == notification.ComponentType
              && (r.Status == Domain.Enums.BloodRequestStatus.Pending
               || r.Status == Domain.Enums.BloodRequestStatus.PartiallyFulfilled),
            cancellationToken);

        BloodRequest bloodRequest;
        if (existingRequest == null)
        {
            bloodRequest = BloodRequest.Create(notification.HospitalId, notification.BloodType,
                notification.ComponentType, notification.Threshold - notification.CurrentUnits,
                Domain.Enums.PriorityLevel.Urgent);
            await _requestRepo.AddAsync(bloodRequest, cancellationToken);
        }
        else
        {
            bloodRequest = existingRequest;
        }

        var eligibleDonors = await _donorRepo.GetEligibleDonorsByBloodTypeAndLocationAsync(
            notification.BloodType, hospital.Latitude, hospital.Longitude, 30, 10, cancellationToken);

        var recentAlertCutoff = DateTime.UtcNow.AddHours(-24);
        foreach (var donor in eligibleDonors.Where(d => !d.OptedOutOfAlerts))
        {
            var hasRecentAlert = await _alertRepo.AnyAsync(
                a => a.DonorId == donor.Id && a.SentAt >= recentAlertCutoff, cancellationToken);

            if (hasRecentAlert) continue;

            var alert = DonorAlert.Create(donor.Id, bloodRequest.Id, donor.PreferredNotificationChannel);
            await _alertRepo.AddAsync(alert, cancellationToken);
            donor.RecordAlertSent();
            _donorRepo.Update(donor);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
