using BloodBank.Domain.Enums;

namespace BloodBank.Application.DTOs;

public class BloodExchangeOfferDto
{
    public Guid Id { get; init; }
    public Guid BloodRequestId { get; init; }
    public Guid OfferingHospitalId { get; init; }
    public string OfferingHospitalName { get; init; } = string.Empty;
    public int UnitsOffered { get; init; }
    public ExchangeOfferStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
}
