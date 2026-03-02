using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.BloodRequests.Commands;

public class CreateBloodRequestCommandHandler : IRequestHandler<CreateBloodRequestCommand, BloodRequestDto>
{
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateBloodRequestCommandHandler(IBloodRequestRepository requestRepo,
        IRepository<Hospital> hospitalRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _requestRepo = requestRepo;
        _hospitalRepo = hospitalRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BloodRequestDto> Handle(CreateBloodRequestCommand request, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalRepo.GetByIdAsync(request.HospitalId, cancellationToken)
            ?? throw new NotFoundException(nameof(Hospital), request.HospitalId);

        var bloodRequest = BloodRequest.Create(request.HospitalId, request.BloodType,
            request.ComponentType, request.UnitsNeeded, request.PriorityLevel);

        await _requestRepo.AddAsync(bloodRequest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new BloodRequestDto
        {
            Id = bloodRequest.Id,
            RequestingHospitalId = bloodRequest.RequestingHospitalId,
            HospitalName = hospital.Name,
            BloodType = bloodRequest.BloodType,
            ComponentType = bloodRequest.ComponentType,
            UnitsNeeded = bloodRequest.UnitsNeeded,
            UnitsFulfilled = bloodRequest.UnitsFulfilled,
            PriorityLevel = bloodRequest.PriorityLevel,
            Status = bloodRequest.Status,
            CreatedAt = bloodRequest.CreatedAt,
            UpdatedAt = bloodRequest.UpdatedAt,
        };
    }
}

public class CancelBloodRequestCommandHandler : IRequestHandler<CancelBloodRequestCommand>
{
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IUnitOfWork _unitOfWork;

    public CancelBloodRequestCommandHandler(IBloodRequestRepository requestRepo, IUnitOfWork unitOfWork)
    {
        _requestRepo = requestRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelBloodRequestCommand request, CancellationToken cancellationToken)
    {
        var bloodRequest = await _requestRepo.GetByIdAsync(request.RequestId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodRequest), request.RequestId);

        if (bloodRequest.RequestingHospitalId != request.HospitalId)
            throw new ForbiddenAccessException("You can only cancel your own requests.");

        bloodRequest.Cancel();
        _requestRepo.Update(bloodRequest);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
