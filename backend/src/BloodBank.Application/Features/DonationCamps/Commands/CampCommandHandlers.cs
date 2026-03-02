using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.DonationCamps.Commands;

public class CreateDonationCampCommandHandler : IRequestHandler<CreateDonationCampCommand, DonationCampDto>
{
    private readonly IRepository<DonationCamp> _campRepo;
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateDonationCampCommandHandler(IRepository<DonationCamp> campRepo,
        IRepository<Hospital> hospitalRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _campRepo = campRepo;
        _hospitalRepo = hospitalRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DonationCampDto> Handle(CreateDonationCampCommand request, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalRepo.GetByIdAsync(request.HospitalId, cancellationToken)
            ?? throw new NotFoundException(nameof(Hospital), request.HospitalId);

        var camp = DonationCamp.Create(request.HospitalId, request.Title, request.Location,
            request.Latitude, request.Longitude, request.EventDate, request.TargetUnits);

        await _campRepo.AddAsync(camp, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<DonationCampDto>(camp);
        return new DonationCampDto
        {
            Id = dto.Id,
            HospitalId = dto.HospitalId,
            HospitalName = hospital.Name,
            Title = dto.Title,
            Location = dto.Location,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            EventDate = dto.EventDate,
            TargetUnits = dto.TargetUnits,
            CollectedUnits = dto.CollectedUnits,
            IsActive = dto.IsActive,
            RegistrationCount = dto.RegistrationCount,
        };
    }
}

public class RegisterForCampCommandHandler : IRequestHandler<RegisterForCampCommand, Guid>
{
    private readonly IRepository<CampRegistration> _regRepo;
    private readonly IRepository<DonationCamp> _campRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterForCampCommandHandler(IRepository<CampRegistration> regRepo,
        IRepository<DonationCamp> campRepo, IDonorRepository donorRepo, IUnitOfWork unitOfWork)
    {
        _regRepo = regRepo;
        _campRepo = campRepo;
        _donorRepo = donorRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(RegisterForCampCommand request, CancellationToken cancellationToken)
    {
        var camp = await _campRepo.GetByIdAsync(request.CampId, cancellationToken)
            ?? throw new NotFoundException(nameof(DonationCamp), request.CampId);

        if (!camp.IsActive || camp.EventDate < DateTime.UtcNow)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Camp", new[] { "Camp is no longer active or event date has passed." } }
            });

        Guid? donorId = null;
        if (request.UserId != null)
        {
            var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken);
            donorId = donor?.Id;
        }

        var registration = CampRegistration.Create(request.CampId, request.Name, request.Email, donorId);
        await _regRepo.AddAsync(registration, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return registration.Id;
    }
}
