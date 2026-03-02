using AutoMapper;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Public.Queries;

public record GetPublicBloodAvailabilityQuery : IRequest<IReadOnlyList<PublicBloodAvailabilityDto>>;

public record SosBloodRequestCommand(
    BloodType BloodType,
    Guid HospitalId,
    string ContactPhone,
    string? Notes = null) : IRequest<Guid>;

public class GetPublicBloodAvailabilityQueryHandler
    : IRequestHandler<GetPublicBloodAvailabilityQuery, IReadOnlyList<PublicBloodAvailabilityDto>>
{
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly ICacheService _cacheService;

    public GetPublicBloodAvailabilityQueryHandler(IBloodInventoryRepository inventoryRepo, ICacheService cacheService)
    {
        _inventoryRepo = inventoryRepo;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<PublicBloodAvailabilityDto>> Handle(
        GetPublicBloodAvailabilityQuery request, CancellationToken cancellationToken)
    {
        const string cacheKey = "public:blood:availability";
        var cached = await _cacheService.GetAsync<IReadOnlyList<PublicBloodAvailabilityDto>>(cacheKey, cancellationToken);
        if (cached != null) return cached;

        var allInventory = await _inventoryRepo.GetAllAsync(cancellationToken);

        var result = allInventory
            .GroupBy(i => new { i.HospitalId, HospitalName = i.Hospital?.Name ?? "Unknown",
                City = i.Hospital?.City ?? "Unknown", RegionName = i.Hospital?.Region?.Name ?? "Unknown" })
            .Select(g => new PublicBloodAvailabilityDto(
                g.Key.HospitalId,
                g.Key.HospitalName,
                g.Key.City,
                g.Key.RegionName,
                g.Select(i => new BloodTypeAvailabilityDto(
                    i.BloodType,
                    i.ComponentType,
                    GetAvailabilityLevel(i.QuantityUnits, i.MinimumThreshold)))
                  .ToList()))
            .ToList();

        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);
        return result;
    }

    private static string GetAvailabilityLevel(int quantity, int threshold) =>
        quantity == 0 ? "Critical"
        : quantity < threshold ? "Low"
        : quantity < threshold * 2 ? "Adequate"
        : "Surplus";
}

public class SosBloodRequestCommandHandler : IRequestHandler<SosBloodRequestCommand, Guid>
{
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IRepository<Domain.Entities.DonorAlert> _alertRepo;
    private readonly IRepository<Domain.Entities.Hospital> _hospitalRepo;
    private readonly IUnitOfWork _unitOfWork;

    public SosBloodRequestCommandHandler(IBloodRequestRepository requestRepo,
        IDonorRepository donorRepo, IRepository<Domain.Entities.DonorAlert> alertRepo,
        IRepository<Domain.Entities.Hospital> hospitalRepo, IUnitOfWork unitOfWork)
    {
        _requestRepo = requestRepo;
        _donorRepo = donorRepo;
        _alertRepo = alertRepo;
        _hospitalRepo = hospitalRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(SosBloodRequestCommand request, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalRepo.GetByIdAsync(request.HospitalId, cancellationToken)
            ?? throw new Application.Common.Exceptions.NotFoundException("Hospital", request.HospitalId);

        var bloodRequest = Domain.Entities.BloodRequest.Create(
            request.HospitalId, request.BloodType,
            ComponentType.WholeBlood, 1, PriorityLevel.Critical);

        await _requestRepo.AddAsync(bloodRequest, cancellationToken);

        var eligibleDonors = await _donorRepo.GetEligibleDonorsByBloodTypeAndLocationAsync(
            request.BloodType, hospital.Latitude, hospital.Longitude, 50, 20, cancellationToken);

        foreach (var donor in eligibleDonors.Where(d => !d.OptedOutOfAlerts))
        {
            var alert = Domain.Entities.DonorAlert.Create(donor.Id, bloodRequest.Id,
                donor.PreferredNotificationChannel);
            await _alertRepo.AddAsync(alert, cancellationToken);
            donor.RecordAlertSent();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return bloodRequest.Id;
    }
}
