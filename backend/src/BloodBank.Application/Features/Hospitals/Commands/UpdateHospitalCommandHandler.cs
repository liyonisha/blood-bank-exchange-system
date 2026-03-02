using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Hospitals.Commands;

public class UpdateHospitalCommandHandler : IRequestHandler<UpdateHospitalCommand, HospitalDto>
{
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IRepository<Region> _regionRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateHospitalCommandHandler(IRepository<Hospital> hospitalRepo,
        IRepository<Region> regionRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _hospitalRepo = hospitalRepo;
        _regionRepo = regionRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<HospitalDto> Handle(UpdateHospitalCommand request, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Hospital), request.Id);
        var region = await _regionRepo.GetByIdAsync(request.RegionId, cancellationToken)
            ?? throw new NotFoundException(nameof(Region), request.RegionId);

        hospital.Update(request.Name, request.Address, request.City, request.RegionId,
            request.Latitude, request.Longitude, request.ContactEmail, request.ContactPhone);

        _hospitalRepo.Update(hospital);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<HospitalDto>(hospital);
        return new HospitalDto
        {
            Id = dto.Id, Name = dto.Name, Address = dto.Address, City = dto.City,
            RegionId = dto.RegionId, RegionName = region.Name,
            Latitude = dto.Latitude, Longitude = dto.Longitude,
            ContactEmail = dto.ContactEmail, ContactPhone = dto.ContactPhone,
            IsActive = dto.IsActive, CreatedAt = dto.CreatedAt,
        };
    }
}
