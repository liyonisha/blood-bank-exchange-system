using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Hospitals.Queries;

public class GetHospitalsQueryHandler :
    IRequestHandler<GetHospitalsQuery, PagedResult<HospitalDto>>,
    IRequestHandler<GetHospitalByIdQuery, HospitalDto>
{
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IMapper _mapper;

    public GetHospitalsQueryHandler(IRepository<Hospital> hospitalRepo, IMapper mapper)
    {
        _hospitalRepo = hospitalRepo;
        _mapper = mapper;
    }

    public async Task<PagedResult<HospitalDto>> Handle(GetHospitalsQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _hospitalRepo.GetPagedAsync(
            h => (request.City == null || h.City == request.City)
              && (request.IsActive == null || h.IsActive == request.IsActive)
              && (request.Search == null || h.Name.Contains(request.Search) || h.City.Contains(request.Search)),
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<HospitalDto>>(items);
        return PagedResult<HospitalDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }

    public async Task<HospitalDto> Handle(GetHospitalByIdQuery request, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Hospital), request.Id);
        return _mapper.Map<HospitalDto>(hospital);
    }
}
