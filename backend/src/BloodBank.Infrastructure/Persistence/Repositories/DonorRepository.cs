using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodBank.Infrastructure.Persistence.Repositories;

public class DonorRepository : GenericRepository<Donor>, IDonorRepository
{
    public DonorRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Donor?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<Donor>> GetEligibleDonorsByBloodTypeAndLocationAsync(
        BloodType bloodType, double hospitalLatitude, double hospitalLongitude,
        double radiusKm, int maxResults, CancellationToken cancellationToken = default)
    {
        var candidates = await _dbSet
            .Where(d => d.BloodType == bloodType
                     && d.AvailabilityStatus == AvailabilityStatus.Available
                     && !d.OptedOutOfAlerts
                     && (d.NextEligibleDate == null || d.NextEligibleDate <= DateTime.UtcNow))
            .ToListAsync(cancellationToken);

        return candidates
            .Select(d => new
            {
                Donor = d,
                DistanceKm = Haversine(hospitalLatitude, hospitalLongitude, d.Latitude, d.Longitude),
                Score = CalculateScore(d, hospitalLatitude, hospitalLongitude)
            })
            .Where(x => x.DistanceKm <= radiusKm)
            .OrderByDescending(x => x.Score)
            .Take(maxResults)
            .Select(x => x.Donor)
            .ToList();
    }

    public async Task<IReadOnlyList<Donor>> GetCompatibleDonorsByLocationAsync(
        BloodType requiredBloodType, double hospitalLatitude, double hospitalLongitude,
        double radiusKm, int maxResults, CancellationToken cancellationToken = default)
    {
        var compatibleTypes = GetCompatibleDonorTypes(requiredBloodType);

        var candidates = await _dbSet
            .Where(d => compatibleTypes.Contains(d.BloodType)
                     && d.AvailabilityStatus == AvailabilityStatus.Available
                     && !d.OptedOutOfAlerts
                     && (d.NextEligibleDate == null || d.NextEligibleDate <= DateTime.UtcNow))
            .ToListAsync(cancellationToken);

        return candidates
            .Select(d => new
            {
                Donor = d,
                DistanceKm = Haversine(hospitalLatitude, hospitalLongitude, d.Latitude, d.Longitude),
                IsExactMatch = d.BloodType == requiredBloodType
            })
            .Where(x => x.DistanceKm <= radiusKm)
            .OrderByDescending(x => x.IsExactMatch)
            .ThenBy(x => x.DistanceKm)
            .Take(maxResults)
            .Select(x => x.Donor)
            .ToList();
    }

    private static double CalculateScore(Donor donor, double hospitalLat, double hospitalLon)
    {
        var distance = Haversine(hospitalLat, hospitalLon, donor.Latitude, donor.Longitude);
        var distanceScore = distance > 0 ? 1.0 / distance * 50 : 50;
        var responseScore = donor.ResponseRate * 30;
        var pointsScore = donor.DonorPoints / 10.0;
        return distanceScore + responseScore + pointsScore;
    }

    private static double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = ToRad(lat2 - lat1);
        var dLon = ToRad(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;

    private static List<BloodType> GetCompatibleDonorTypes(BloodType recipient) => recipient switch
    {
        BloodType.ABPositive => Enum.GetValues<BloodType>().ToList(),
        BloodType.ABNegative => new() { BloodType.ABNegative, BloodType.ANegative, BloodType.BNegative, BloodType.ONegative },
        BloodType.APositive => new() { BloodType.APositive, BloodType.ANegative, BloodType.OPositive, BloodType.ONegative },
        BloodType.ANegative => new() { BloodType.ANegative, BloodType.ONegative },
        BloodType.BPositive => new() { BloodType.BPositive, BloodType.BNegative, BloodType.OPositive, BloodType.ONegative },
        BloodType.BNegative => new() { BloodType.BNegative, BloodType.ONegative },
        BloodType.OPositive => new() { BloodType.OPositive, BloodType.ONegative },
        BloodType.ONegative => new() { BloodType.ONegative },
        _ => new() { recipient }
    };
}
