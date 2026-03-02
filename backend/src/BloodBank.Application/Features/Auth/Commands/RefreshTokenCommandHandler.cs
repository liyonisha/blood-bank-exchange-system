using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Auth.Commands;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;

    public RefreshTokenCommandHandler(IIdentityService identityService, IJwtService jwtService)
    {
        _identityService = identityService;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (!_jwtService.ValidateToken(request.AccessToken, out var userId) || userId == null)
            throw new ForbiddenAccessException("Invalid access token.");

        var storedToken = await _identityService.GetRefreshTokenAsync(userId);
        if (storedToken != request.RefreshToken)
            throw new ForbiddenAccessException("Invalid refresh token.");

        var userInfo = await _identityService.GetUserInfoAsync(userId);
        if (!userInfo.Valid)
            throw new NotFoundException("User", userId);
        var email = userInfo.Email;
        var role = userInfo.Role;
        var hospitalId = userInfo.HospitalId;

        var accessToken = _jwtService.GenerateAccessToken(userId, email, role, hospitalId);
        var newRefreshToken = _jwtService.GenerateRefreshToken();
        await _identityService.SetRefreshTokenAsync(userId, newRefreshToken);

        return new AuthResponseDto(accessToken, newRefreshToken, DateTime.UtcNow.AddMinutes(15), userId, email, role);
    }
}
