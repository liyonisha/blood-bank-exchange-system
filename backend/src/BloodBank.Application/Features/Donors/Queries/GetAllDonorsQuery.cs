using AutoMapper;
using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Donors.Queries;

public record GetAllDonorsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    string? BloodType = null) : IRequest<PagedResult<DonorDto>>;

public class GetAllDonorsQueryHandler : IRequestHandler<GetAllDonorsQuery, PagedResult<DonorDto>>
{
    private readonly IDonorRepository _donorRepo;
    private readonly IMapper _mapper;

    public GetAllDonorsQueryHandler(IDonorRepository donorRepo, IMapper mapper)
    {
        _donorRepo = donorRepo;
        _mapper = mapper;
    }

    public async Task<PagedResult<DonorDto>> Handle(GetAllDonorsQuery request, CancellationToken cancellationToken)
    {
        var result = await _donorRepo.GetPagedAsync(
            d => (request.Search == null || d.FullName.Contains(request.Search))
              && (request.BloodType == null || d.BloodType.ToString() == request.BloodType),
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return PagedResult<DonorDto>.Create(
            _mapper.Map<IReadOnlyList<DonorDto>>(result.Items),
            result.TotalCount,
            request.PageNumber,
            request.PageSize);
    }
}
