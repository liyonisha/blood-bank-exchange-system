using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string AccessToken, string RefreshToken) : IRequest<AuthResponseDto>;
