using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Interfaces;

public interface IBloodInventoryRepository : IRepository<BloodInventory>
{
    Task<BloodInventory?> GetByHospitalAndTypeAsync(Guid hospitalId, BloodType bloodType,
        ComponentType componentType, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BloodInventory>> GetByHospitalAsync(Guid hospitalId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BloodInventory>> GetBelowThresholdAsync(CancellationToken cancellationToken = default);
}
