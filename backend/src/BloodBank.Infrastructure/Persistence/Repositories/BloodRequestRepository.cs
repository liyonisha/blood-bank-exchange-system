using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodBank.Infrastructure.Persistence.Repositories;

public class BloodRequestRepository : GenericRepository<BloodRequest>, IBloodRequestRepository
{
    public BloodRequestRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<BloodRequest>> GetActiveRequestsByRegionAsync(Guid regionId,
        CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(r => r.RequestingHospital)
            .Where(r => r.RequestingHospital!.RegionId == regionId
                     && (r.Status == BloodRequestStatus.Pending || r.Status == BloodRequestStatus.PartiallyFulfilled))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BloodRequest>> GetByHospitalAsync(Guid hospitalId,
        CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(r => r.RequestingHospital)
            .Where(r => r.RequestingHospitalId == hospitalId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BloodRequest>> GetActiveRequestsAsync(BloodType? bloodType = null,
        ComponentType? componentType = null, PriorityLevel? priorityLevel = null,
        CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(r => r.RequestingHospital)
            .Where(r => (r.Status == BloodRequestStatus.Pending || r.Status == BloodRequestStatus.PartiallyFulfilled)
                     && (bloodType == null || r.BloodType == bloodType)
                     && (componentType == null || r.ComponentType == componentType)
                     && (priorityLevel == null || r.PriorityLevel == priorityLevel))
            .OrderByDescending(r => r.PriorityLevel)
            .ThenBy(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
}
