using MediatR;

namespace BloodBank.Application.Features.Hospitals.Commands;

public record DeleteHospitalCommand(Guid Id) : IRequest;
