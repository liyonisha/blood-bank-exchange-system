using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.DonationCamps.Commands;

public record CreateDonationCampCommand(
    Guid HospitalId,
    string Title,
    string Location,
    double Latitude,
    double Longitude,
    DateTime EventDate,
    int TargetUnits) : IRequest<DonationCampDto>;

public record RegisterForCampCommand(
    Guid CampId,
    string Name,
    string Email,
    string? UserId = null) : IRequest<Guid>;
