using AutoMapper;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.BloodInventory.Queries;

public class GetInventoryQueryHandler : IRequestHandler<GetHospitalInventoryQuery, IReadOnlyList<BloodInventoryDto>>
{
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IMapper _mapper;

    public GetInventoryQueryHandler(IBloodInventoryRepository inventoryRepo, IMapper mapper)
    {
        _inventoryRepo = inventoryRepo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BloodInventoryDto>> Handle(GetHospitalInventoryQuery request,
        CancellationToken cancellationToken)
    {
        var inventory = await _inventoryRepo.GetByHospitalAsync(request.HospitalId, cancellationToken);
        return _mapper.Map<IReadOnlyList<BloodInventoryDto>>(inventory);
    }
}
