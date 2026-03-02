using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.BloodTransfers.Commands;

public record ConfirmCrossMatchCommand(Guid TransferId, Guid HospitalId) : IRequest<BloodTransferDto>;
