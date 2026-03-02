using BloodBank.Application.Common.Models;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Regions.Queries;

public record RegionDto(Guid Id, string Name, string? Description);

public record GetRegionsQuery : IRequest<PagedResult<RegionDto>>;

public class GetRegionsQueryHandler : IRequestHandler<GetRegionsQuery, PagedResult<RegionDto>>
{
    private readonly IRepository<Region> _regionRepo;

    public GetRegionsQueryHandler(IRepository<Region> regionRepo)
    {
        _regionRepo = regionRepo;
    }

    public async Task<PagedResult<RegionDto>> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _regionRepo.GetPagedAsync(_ => true, 1, 200, cancellationToken);
        var dtos = items.Select(r => new RegionDto(r.Id, r.Name, r.Description)).ToList();
        return PagedResult<RegionDto>.Create(dtos, total, 1, 200);
    }
}
