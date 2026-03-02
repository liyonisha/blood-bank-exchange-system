using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Interfaces;

public interface IBloodUnitRepository : IRepository<BloodUnit>
{
    Task<IReadOnlyList<BloodUnit>> GetExpiringUnitsAsync(int daysThreshold,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BloodUnit>> GetByDonorAsync(Guid donorId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BloodUnit>> GetByHospitalAsync(Guid hospitalId,
        BloodUnitStatus? status = null, CancellationToken cancellationToken = default);
}
