using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;
