using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Interfaces;

public interface IDonorRepository : IRepository<Donor>
{
    Task<Donor?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Donor>> GetEligibleDonorsByBloodTypeAndLocationAsync(
        BloodType bloodType,
        double hospitalLatitude,
        double hospitalLongitude,
        double radiusKm,
        int maxResults,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Donor>> GetCompatibleDonorsByLocationAsync(
        BloodType requiredBloodType,
        double hospitalLatitude,
        double hospitalLongitude,
        double radiusKm,
        int maxResults,
        CancellationToken cancellationToken = default);
}
