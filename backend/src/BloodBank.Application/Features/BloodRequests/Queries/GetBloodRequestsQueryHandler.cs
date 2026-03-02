using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.BloodRequests.Queries;

public class GetBloodRequestsQueryHandler :
    IRequestHandler<GetBloodRequestsQuery, PagedResult<BloodRequestDto>>,
    IRequestHandler<GetBloodRequestByIdQuery, BloodRequestDto>,
    IRequestHandler<GetBloodRequestOffersQuery, IReadOnlyList<BloodExchangeOfferDto>>
{
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IRepository<BloodExchangeOffer> _offerRepo;
    private readonly IMapper _mapper;

    public GetBloodRequestsQueryHandler(IBloodRequestRepository requestRepo,
        IRepository<BloodExchangeOffer> offerRepo, IMapper mapper)
    {
        _requestRepo = requestRepo;
        _offerRepo = offerRepo;
        _mapper = mapper;
    }

    public async Task<PagedResult<BloodRequestDto>> Handle(GetBloodRequestsQuery request, CancellationToken cancellationToken)
    {
        var activeRequests = await _requestRepo.GetActiveRequestsAsync(
            request.BloodType, request.ComponentType, request.PriorityLevel, cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<BloodRequestDto>>(activeRequests);
        return PagedResult<BloodRequestDto>.Create(dtos, activeRequests.Count,
            request.PageNumber, request.PageSize);
    }

    public async Task<BloodRequestDto> Handle(GetBloodRequestByIdQuery request, CancellationToken cancellationToken)
    {
        var bloodRequest = await _requestRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodRequest), request.Id);
        return _mapper.Map<BloodRequestDto>(bloodRequest);
    }

    public async Task<IReadOnlyList<BloodExchangeOfferDto>> Handle(GetBloodRequestOffersQuery request,
        CancellationToken cancellationToken)
    {
        var offers = await _offerRepo.FindAsync(o => o.BloodRequestId == request.RequestId, cancellationToken);
        return _mapper.Map<IReadOnlyList<BloodExchangeOfferDto>>(offers);
    }
}
