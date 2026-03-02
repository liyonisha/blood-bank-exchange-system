using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.BloodExchangeOffers.Commands;

public record SubmitExchangeOfferCommand(
    Guid BloodRequestId,
    Guid OfferingHospitalId,
    int UnitsOffered) : IRequest<BloodExchangeOfferDto>;

public record AcceptExchangeOfferCommand(Guid OfferId, Guid AcceptingHospitalId) : IRequest<BloodTransferDto>;

public record RejectExchangeOfferCommand(Guid OfferId, Guid RejectingHospitalId) : IRequest;
