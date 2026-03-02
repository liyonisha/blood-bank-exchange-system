using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(IIdentityService identityService, IJwtService jwtService)
    {
        _identityService = identityService;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var (succeeded, userId, email, role, hospitalId) =
            await _identityService.ValidateCredentialsAsync(request.Email, request.Password);

        if (!succeeded)
            throw new ForbiddenAccessException("Invalid credentials.");

        var accessToken = _jwtService.GenerateAccessToken(userId, email, role, hospitalId);
        var refreshToken = _jwtService.GenerateRefreshToken();
        await _identityService.SetRefreshTokenAsync(userId, refreshToken);

        return new AuthResponseDto(accessToken, refreshToken, DateTime.UtcNow.AddMinutes(15), userId, email, role);
    }
}
