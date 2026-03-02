using AutoMapper;
using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.DonationCamps.Queries;

public record GetCampsQuery(bool? IsActive = null, int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<DonationCampDto>>;

public class GetCampsQueryHandler : IRequestHandler<GetCampsQuery, PagedResult<DonationCampDto>>
{
    private readonly IRepository<DonationCamp> _campRepo;
    private readonly IMapper _mapper;

    public GetCampsQueryHandler(IRepository<DonationCamp> campRepo, IMapper mapper)
    {
        _campRepo = campRepo;
        _mapper = mapper;
    }

    public async Task<PagedResult<DonationCampDto>> Handle(GetCampsQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _campRepo.GetPagedAsync(
            c => request.IsActive == null || c.IsActive == request.IsActive,
            request.PageNumber, request.PageSize, cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<DonationCampDto>>(items);
        return PagedResult<DonationCampDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
