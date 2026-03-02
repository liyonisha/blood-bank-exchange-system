using BloodBank.Application.DTOs;
using BloodBank.Domain.Enums;
using MediatR;

namespace BloodBank.Application.Features.DonorAlerts.Commands;

public record RespondToAlertCommand(Guid AlertId, string UserId, AlertResponse Response) : IRequest<DonorAlertDto>;

public record GetDonorAlertsQuery(string UserId) : IRequest<IReadOnlyList<DonorAlertDto>>;
