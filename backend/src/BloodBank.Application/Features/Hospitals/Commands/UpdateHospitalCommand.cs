using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.Hospitals.Commands;

public record UpdateHospitalCommand(
    Guid Id,
    string Name,
    string Address,
    string City,
    Guid RegionId,
    double Latitude,
    double Longitude,
    string ContactEmail,
    string ContactPhone) : IRequest<HospitalDto>;
