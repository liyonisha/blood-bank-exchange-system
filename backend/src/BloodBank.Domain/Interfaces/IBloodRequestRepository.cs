using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Interfaces;

public interface IBloodRequestRepository : IRepository<BloodRequest>
{
    Task<IReadOnlyList<BloodRequest>> GetActiveRequestsByRegionAsync(Guid regionId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BloodRequest>> GetByHospitalAsync(Guid hospitalId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BloodRequest>> GetActiveRequestsAsync(BloodType? bloodType = null,
        ComponentType? componentType = null, PriorityLevel? priorityLevel = null,
        CancellationToken cancellationToken = default);
}
