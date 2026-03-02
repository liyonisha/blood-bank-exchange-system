using BloodBank.Application.DTOs;
using BloodBank.Domain.Enums;
using MediatR;

namespace BloodBank.Application.Features.Donors.Commands;

public record UpdateDonorProfileCommand(
    string UserId,
    string FullName,
    double Weight,
    string Phone,
    double Latitude,
    double Longitude,
    NotificationChannel PreferredChannel,
    bool OptedOutOfAlerts) : IRequest<DonorDto>;
