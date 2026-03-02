using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Enums;
using MediatR;

namespace BloodBank.Application.Features.BloodRequests.Queries;

public record GetBloodRequestsQuery(
    BloodType? BloodType = null,
    ComponentType? ComponentType = null,
    PriorityLevel? PriorityLevel = null,
    Guid? RegionId = null,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PagedResult<BloodRequestDto>>;

public record GetBloodRequestByIdQuery(Guid Id) : IRequest<BloodRequestDto>;

public record GetBloodRequestOffersQuery(Guid RequestId) : IRequest<IReadOnlyList<BloodExchangeOfferDto>>;
