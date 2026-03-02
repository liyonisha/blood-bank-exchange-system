using BloodBank.Application.Common.Models;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Admin.Queries;

public record GetAuditLogsQuery(int PageNumber = 1, int PageSize = 50) : IRequest<PagedResult<AuditLog>>;

public record GetSystemDashboardQuery : IRequest<SystemDashboardDto>;

// ─── DTOs ─────────────────────────────────────────────────────────────────────
public record TrendItemDto(string Date, int Count);
public record BloodAvailabilityItemDto(string BloodType, int AvailableUnits, int CriticalCount);

public record SystemDashboardDto(
    int TotalHospitals,
    int ActiveHospitals,
    int TotalDonors,
    int ActiveDonors,
    int PendingRequests,
    int CriticalInventories,
    int TotalTransfersThisMonth,
    IReadOnlyList<BloodAvailabilityItemDto> BloodAvailability,
    IReadOnlyList<TrendItemDto> RequestTrend,
    IReadOnlyList<TrendItemDto> DonorRegistrationTrend);

// ─── Audit log handler ────────────────────────────────────────────────────────
public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, PagedResult<AuditLog>>
{
    private readonly IRepository<AuditLog> _auditRepo;

    public GetAuditLogsQueryHandler(IRepository<AuditLog> auditRepo)
    {
        _auditRepo = auditRepo;
    }

    public async Task<PagedResult<AuditLog>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var result = await _auditRepo.GetPagedAsync(null, request.PageNumber, request.PageSize, cancellationToken);
        return PagedResult<AuditLog>.Create(result.Items, result.TotalCount, request.PageNumber, request.PageSize);
    }
}

// ─── Dashboard handler ────────────────────────────────────────────────────────
public class GetSystemDashboardQueryHandler : IRequestHandler<GetSystemDashboardQuery, SystemDashboardDto>
{
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IRepository<BloodTransfer> _transferRepo;
    private readonly IRepository<DonorAlert> _alertRepo;
    private readonly IRepository<Domain.Entities.BloodInventory> _inventoryRepo;

    public GetSystemDashboardQueryHandler(
        IRepository<Hospital> hospitalRepo,
        IDonorRepository donorRepo,
        IBloodRequestRepository requestRepo,
        IRepository<BloodTransfer> transferRepo,
        IRepository<DonorAlert> alertRepo,
        IRepository<Domain.Entities.BloodInventory> inventoryRepo)
    {
        _hospitalRepo = hospitalRepo;
        _donorRepo    = donorRepo;
        _requestRepo  = requestRepo;
        _transferRepo = transferRepo;
        _alertRepo    = alertRepo;
        _inventoryRepo = inventoryRepo;
    }

    public async Task<SystemDashboardDto> Handle(GetSystemDashboardQuery request, CancellationToken cancellationToken)
    {
        // ── Counts ──────────────────────────────────────────────────────────────
        var totalHospitals  = await _hospitalRepo.CountAsync(_ => true, cancellationToken);
        var activeHospitals = await _hospitalRepo.CountAsync(h => h.IsActive, cancellationToken);
        var totalDonors     = await _donorRepo.CountAsync(_ => true, cancellationToken);
        var activeDonors    = await _donorRepo.CountAsync(
            d => d.AvailabilityStatus == Domain.Enums.AvailabilityStatus.Available, cancellationToken);
        var pendingRequests = await _requestRepo.CountAsync(
            r => r.Status == Domain.Enums.BloodRequestStatus.Pending
              || r.Status == Domain.Enums.BloodRequestStatus.PartiallyFulfilled, cancellationToken);

        // ── Critical inventories (below threshold) ──────────────────────────────
        var allInventory     = await _inventoryRepo.GetAllAsync(cancellationToken);
        var criticalCount    = allInventory.Count(i => i.IsBelowThreshold());
        var thisMonthStart   = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var monthTransfers   = await _transferRepo.CountAsync(
            t => t.TransferredAt >= thisMonthStart, cancellationToken);

        // ── Blood availability by blood type ────────────────────────────────────
        var bloodAvailability = allInventory
            .GroupBy(i => i.BloodType.ToString())
            .Select(g => new BloodAvailabilityItemDto(
                g.Key,
                g.Sum(i => i.QuantityUnits),
                g.Count(i => i.IsBelowThreshold())))
            .OrderBy(b => b.BloodType)
            .ToList();

        // ── Request trend (last 30 days) ────────────────────────────────────────
        var thirtyDaysAgo  = DateTime.UtcNow.AddDays(-30).Date;
        var recentRequests = await _requestRepo.FindAsync(
            r => r.CreatedAt >= thirtyDaysAgo, cancellationToken);
        var requestTrend   = recentRequests
            .GroupBy(r => r.CreatedAt.Date)
            .Select(g => new TrendItemDto(g.Key.ToString("yyyy-MM-dd"), g.Count()))
            .OrderBy(t => t.Date)
            .ToList();

        // ── Donor registration trend (last 30 days) ─────────────────────────────
        var recentDonors  = await _donorRepo.FindAsync(
            d => d.CreatedAt >= thirtyDaysAgo, cancellationToken);
        var donorTrend    = recentDonors
            .GroupBy(d => d.CreatedAt.Date)
            .Select(g => new TrendItemDto(g.Key.ToString("yyyy-MM-dd"), g.Count()))
            .OrderBy(t => t.Date)
            .ToList();

        return new SystemDashboardDto(
            totalHospitals, activeHospitals,
            totalDonors, activeDonors,
            pendingRequests, criticalCount,
            monthTransfers,
            bloodAvailability, requestTrend, donorTrend);
    }
}
