using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.DonorAlerts.Commands;

public class RespondToAlertCommandHandler : IRequestHandler<RespondToAlertCommand, DonorAlertDto>
{
    private readonly IRepository<DonorAlert> _alertRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RespondToAlertCommandHandler(IRepository<DonorAlert> alertRepo,
        IDonorRepository donorRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _alertRepo = alertRepo;
        _donorRepo = donorRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DonorAlertDto> Handle(RespondToAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _alertRepo.GetByIdAsync(request.AlertId, cancellationToken)
            ?? throw new NotFoundException(nameof(DonorAlert), request.AlertId);

        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        if (alert.DonorId != donor.Id)
            throw new ForbiddenAccessException("Alert does not belong to this donor.");

        alert.Respond(request.Response);
        _alertRepo.Update(alert);

        if (request.Response == AlertResponse.Accepted)
            donor.RecordAlertAccepted();
        _donorRepo.Update(donor);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<DonorAlertDto>(alert);
    }
}

public class GetDonorAlertsQueryHandler : IRequestHandler<GetDonorAlertsQuery, IReadOnlyList<DonorAlertDto>>
{
    private readonly IRepository<DonorAlert> _alertRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IMapper _mapper;

    public GetDonorAlertsQueryHandler(IRepository<DonorAlert> alertRepo,
        IDonorRepository donorRepo, IMapper mapper)
    {
        _alertRepo = alertRepo;
        _donorRepo = donorRepo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<DonorAlertDto>> Handle(GetDonorAlertsQuery request,
        CancellationToken cancellationToken)
    {
        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        var alerts = await _alertRepo.FindAsync(a => a.DonorId == donor.Id, cancellationToken);
        return _mapper.Map<IReadOnlyList<DonorAlertDto>>(alerts.OrderByDescending(a => a.SentAt).ToList());
    }
}
