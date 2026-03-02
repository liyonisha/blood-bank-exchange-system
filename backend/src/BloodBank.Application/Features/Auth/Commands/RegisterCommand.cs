using BloodBank.Application.DTOs;
using BloodBank.Domain.Enums;
using MediatR;

namespace BloodBank.Application.Features.Auth.Commands;

public record RegisterCommand(
    string Email,
    string Password,
    string FullName,
    string Role,
    string? Phone = null,
    BloodType? BloodType = null,
    DateTime? DateOfBirth = null,
    double? Weight = null,
    double? Latitude = null,
    double? Longitude = null,
    Guid? HospitalId = null) : IRequest<AuthResponseDto>;
