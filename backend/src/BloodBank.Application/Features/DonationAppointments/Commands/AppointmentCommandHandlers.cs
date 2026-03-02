using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Application.Helpers;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BloodBank.Application.Features.DonationAppointments.Commands;

public class BookAppointmentCommandHandler : IRequestHandler<BookAppointmentCommand, DonationAppointmentDto>
{
    private readonly IRepository<DonationAppointment> _appointmentRepo;
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IIdentityService _identityService;
    private readonly INotificationService _notificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<BookAppointmentCommandHandler> _logger;

    public BookAppointmentCommandHandler(IRepository<DonationAppointment> appointmentRepo,
        IRepository<Hospital> hospitalRepo,
        IDonorRepository donorRepo, IIdentityService identityService,
        INotificationService notificationService,
        IUnitOfWork unitOfWork, IMapper mapper,
        ILogger<BookAppointmentCommandHandler> logger)
    {
        _appointmentRepo = appointmentRepo;
        _hospitalRepo = hospitalRepo;
        _donorRepo = donorRepo;
        _identityService = identityService;
        _notificationService = notificationService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<DonationAppointmentDto> Handle(BookAppointmentCommand request,
        CancellationToken cancellationToken)
    {
        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        if (!donor.IsEligible)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Eligibility", new[] { $"Donor is not eligible. Next eligible date: {donor.NextEligibleDate?.ToString("yyyy-MM-dd") ?? "N/A"}" } }
            });

        if (request.ScheduledAt <= DateTime.Now)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "ScheduledAt", new[] { "Appointment must be scheduled in the future." } }
            });

        var appointment = DonationAppointment.Create(donor.Id, request.HospitalId,
            request.ScheduledAt, request.BloodRequestId);

        await _appointmentRepo.AddAsync(appointment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Send confirmation email (fire-and-forget)
        _ = Task.Run(async () =>
        {
            try
            {
                var hospital = await _hospitalRepo.GetByIdAsync(request.HospitalId, CancellationToken.None);
                var userInfo = await _identityService.GetUserInfoAsync(request.UserId);
                var hospitalName = hospital?.Name ?? "the hospital";
                var dateTimeStr = request.ScheduledAt.ToString("dddd, dd MMMM yyyy 'at' HH:mm UTC");

                var emailBody = NotificationTemplates.AppointmentConfirmation(
                    donor.FullName, hospitalName, dateTimeStr);

                await _notificationService.SendEmailAsync(
                    userInfo.Email,
                    "Appointment Confirmed – BloodBank",
                    emailBody);

                // Also send SMS if donor has a phone
                if (!string.IsNullOrWhiteSpace(donor.Phone))
                {
                    var smsText = NotificationTemplates.SmsAppointmentReminder(
                        donor.FullName, hospitalName, dateTimeStr);
                    // Send SMS only if the donor prefers it
                    if (donor.PreferredNotificationChannel == Domain.Enums.NotificationChannel.SMS)
                        await _notificationService.SendSmsAsync(donor.Phone, smsText);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send appointment confirmation for donor {DonorId}", donor.Id);
            }
        });

        return _mapper.Map<DonationAppointmentDto>(appointment);
    }
}

public class RescheduleAppointmentCommandHandler : IRequestHandler<RescheduleAppointmentCommand, DonationAppointmentDto>
{
    private readonly IRepository<DonationAppointment> _appointmentRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RescheduleAppointmentCommandHandler(IRepository<DonationAppointment> appointmentRepo,
        IDonorRepository donorRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _appointmentRepo = appointmentRepo;
        _donorRepo = donorRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DonationAppointmentDto> Handle(RescheduleAppointmentCommand request,
        CancellationToken cancellationToken)
    {
        var appointment = await _appointmentRepo.GetByIdAsync(request.AppointmentId, cancellationToken)
            ?? throw new NotFoundException(nameof(DonationAppointment), request.AppointmentId);

        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        if (appointment.DonorId != donor.Id)
            throw new ForbiddenAccessException("Cannot edit another donor's appointment.");

        if (request.ScheduledAt <= DateTime.Now)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "ScheduledAt", new[] { "Appointment must be scheduled in the future." } }
            });

        appointment.Reschedule(request.HospitalId, request.ScheduledAt);
        _appointmentRepo.Update(appointment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DonationAppointmentDto>(appointment);
    }
}

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand>
{
    private readonly IRepository<DonationAppointment> _appointmentRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IUnitOfWork _unitOfWork;

    public CancelAppointmentCommandHandler(IRepository<DonationAppointment> appointmentRepo,
        IDonorRepository donorRepo, IUnitOfWork unitOfWork)
    {
        _appointmentRepo = appointmentRepo;
        _donorRepo = donorRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _appointmentRepo.GetByIdAsync(request.AppointmentId, cancellationToken)
            ?? throw new NotFoundException(nameof(DonationAppointment), request.AppointmentId);

        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        if (appointment.DonorId != donor.Id)
            throw new ForbiddenAccessException("Cannot cancel another donor's appointment.");

        appointment.Cancel();
        _appointmentRepo.Update(appointment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public class CompleteAppointmentCommandHandler : IRequestHandler<CompleteAppointmentCommand, DonationAppointmentDto>
{
    private readonly IRepository<DonationAppointment> _appointmentRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CompleteAppointmentCommandHandler(IRepository<DonationAppointment> appointmentRepo,
        IDonorRepository donorRepo, IBloodInventoryRepository inventoryRepo,
        IUnitOfWork unitOfWork, IMapper mapper)
    {
        _appointmentRepo = appointmentRepo;
        _donorRepo = donorRepo;
        _inventoryRepo = inventoryRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DonationAppointmentDto> Handle(CompleteAppointmentCommand request,
        CancellationToken cancellationToken)
    {
        var appointment = await _appointmentRepo.GetByIdAsync(request.AppointmentId, cancellationToken)
            ?? throw new NotFoundException(nameof(DonationAppointment), request.AppointmentId);

        var donor = await _donorRepo.GetByIdAsync(appointment.DonorId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), appointment.DonorId);

        appointment.Complete(request.HemoglobinLevel, request.BloodPressure,
            request.UnitsCollected, request.Notes);

        donor.RecordDonation(Domain.Enums.ComponentType.WholeBlood, request.UnitsCollected);

        _appointmentRepo.Update(appointment);
        _donorRepo.Update(donor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DonationAppointmentDto>(appointment);
    }
}
