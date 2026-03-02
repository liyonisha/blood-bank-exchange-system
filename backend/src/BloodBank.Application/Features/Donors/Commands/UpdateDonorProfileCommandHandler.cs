using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Donors.Commands;

public class UpdateDonorProfileCommandHandler : IRequestHandler<UpdateDonorProfileCommand, DonorDto>
{
    private readonly IDonorRepository _donorRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateDonorProfileCommandHandler(IDonorRepository donorRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _donorRepo = donorRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DonorDto> Handle(UpdateDonorProfileCommand request, CancellationToken cancellationToken)
    {
        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        donor.UpdateProfile(request.FullName, request.Weight, request.Phone,
            request.PreferredChannel, request.OptedOutOfAlerts);
        donor.UpdateLocation(request.Latitude, request.Longitude);

        _donorRepo.Update(donor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DonorDto>(donor);
    }
}
