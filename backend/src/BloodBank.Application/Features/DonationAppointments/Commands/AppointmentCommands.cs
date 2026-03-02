using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.DonationAppointments.Commands;

public record BookAppointmentCommand(
    string UserId,
    Guid HospitalId,
    DateTime ScheduledAt,
    Guid? BloodRequestId = null) : IRequest<DonationAppointmentDto>;

public record CancelAppointmentCommand(Guid AppointmentId, string UserId) : IRequest;

public record RescheduleAppointmentCommand(
    Guid AppointmentId,
    string UserId,
    Guid HospitalId,
    DateTime ScheduledAt) : IRequest<DonationAppointmentDto>;

public record CompleteAppointmentCommand(
    Guid AppointmentId,
    double HemoglobinLevel,
    string BloodPressure,
    int UnitsCollected,
    string? Notes = null) : IRequest<DonationAppointmentDto>;
