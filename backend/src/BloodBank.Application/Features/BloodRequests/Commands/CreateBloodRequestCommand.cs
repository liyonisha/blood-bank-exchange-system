using BloodBank.Application.DTOs;
using BloodBank.Domain.Enums;
using MediatR;

namespace BloodBank.Application.Features.BloodRequests.Commands;

public record CreateBloodRequestCommand(
    Guid HospitalId,
    BloodType BloodType,
    ComponentType ComponentType,
    int UnitsNeeded,
    PriorityLevel PriorityLevel) : IRequest<BloodRequestDto>;

public record CancelBloodRequestCommand(Guid RequestId, Guid HospitalId) : IRequest;
