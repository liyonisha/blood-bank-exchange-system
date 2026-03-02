using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodBank.Infrastructure.Persistence.Repositories;

public class BloodUnitRepository : GenericRepository<BloodUnit>, IBloodUnitRepository
{
    public BloodUnitRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<BloodUnit>> GetExpiringUnitsAsync(int daysThreshold,
        CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(daysThreshold);
        return await _dbSet
            .Where(u => u.Status == BloodUnitStatus.Available && u.ExpiresAt <= cutoff)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BloodUnit>> GetByDonorAsync(Guid donorId,
        CancellationToken cancellationToken = default)
        => await _dbSet.Where(u => u.DonorId == donorId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BloodUnit>> GetByHospitalAsync(Guid hospitalId,
        BloodUnitStatus? status = null, CancellationToken cancellationToken = default)
        => await _dbSet
            .Where(u => u.HospitalId == hospitalId && (status == null || u.Status == status))
            .ToListAsync(cancellationToken);
}
