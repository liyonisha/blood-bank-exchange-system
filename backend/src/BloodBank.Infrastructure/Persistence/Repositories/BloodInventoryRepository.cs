using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodBank.Infrastructure.Persistence.Repositories;

public class BloodInventoryRepository : GenericRepository<BloodInventory>, IBloodInventoryRepository
{
    public BloodInventoryRepository(ApplicationDbContext context) : base(context) { }

    public async Task<BloodInventory?> GetByHospitalAndTypeAsync(Guid hospitalId, BloodType bloodType,
        ComponentType componentType, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(
            i => i.HospitalId == hospitalId && i.BloodType == bloodType && i.ComponentType == componentType,
            cancellationToken);

    public async Task<IReadOnlyList<BloodInventory>> GetByHospitalAsync(Guid hospitalId,
        CancellationToken cancellationToken = default)
        => await _dbSet.Include(i => i.Hospital)
            .Where(i => i.HospitalId == hospitalId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BloodInventory>> GetBelowThresholdAsync(
        CancellationToken cancellationToken = default)
        => await _dbSet.Include(i => i.Hospital)
            .Where(i => i.QuantityUnits < i.MinimumThreshold)
            .ToListAsync(cancellationToken);
}
