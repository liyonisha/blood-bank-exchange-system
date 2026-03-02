using AutoMapper;
using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.BloodTransfers.Queries;

public class GetTransfersQueryHandler : IRequestHandler<GetTransfersQuery, PagedResult<BloodTransferDto>>
{
    private readonly IRepository<BloodTransfer> _transferRepo;
    private readonly IMapper _mapper;

    public GetTransfersQueryHandler(IRepository<BloodTransfer> transferRepo, IMapper mapper)
    {
        _transferRepo = transferRepo;
        _mapper = mapper;
    }

    public async Task<PagedResult<BloodTransferDto>> Handle(GetTransfersQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _transferRepo.GetPagedAsync(
            t => request.HospitalId == null
              || t.FromHospitalId == request.HospitalId
              || t.ToHospitalId == request.HospitalId,
            request.PageNumber, request.PageSize, cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<BloodTransferDto>>(items);
        return PagedResult<BloodTransferDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
