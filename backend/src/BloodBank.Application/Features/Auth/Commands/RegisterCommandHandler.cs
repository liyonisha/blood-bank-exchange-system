using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BloodBank.Application.Features.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;
    private readonly IDonorRepository _donorRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(IIdentityService identityService, IJwtService jwtService,
        IDonorRepository donorRepository, IUnitOfWork unitOfWork,
        INotificationService notificationService, ILogger<RegisterCommandHandler> logger)
    {
        _identityService = identityService;
        _jwtService = jwtService;
        _donorRepository = donorRepository;
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var (succeeded, userId, errors) = await _identityService.CreateUserAsync(
            request.Email, request.Password, request.Role, request.HospitalId);

        if (!succeeded)
            throw new ValidationException(
                errors.GroupBy(_ => "Error", e => e).ToDictionary(g => g.Key, g => g.ToArray()));

        if (request.Role == "Donor" && request.BloodType.HasValue
            && request.DateOfBirth.HasValue && request.Weight.HasValue)
        {
            var donor = Donor.Create(userId, request.FullName, request.BloodType.Value,
                request.DateOfBirth.Value, request.Weight.Value, request.Phone ?? string.Empty,
                request.Latitude ?? 0, request.Longitude ?? 0);

            await _donorRepository.AddAsync(donor, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var accessToken = _jwtService.GenerateAccessToken(userId, request.Email, request.Role, request.HospitalId);
        var refreshToken = _jwtService.GenerateRefreshToken();
        await _identityService.SetRefreshTokenAsync(userId, refreshToken);

        // Send welcome email + SMS (fire-and-forget so it doesn't block registration)
        _ = Task.Run(async () =>
        {
            var displayName = string.IsNullOrWhiteSpace(request.FullName) ? request.Email : request.FullName;

            // Welcome email
            try
            {
                var subject = "Welcome to BloodBank – Your Account is Ready";
                var body = BloodBank.Application.Helpers.NotificationTemplates.WelcomeEmail(displayName, request.Role);
                await _notificationService.SendEmailAsync(request.Email, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send welcome email to {Email}", request.Email);
            }

            // Welcome SMS (only if phone number was provided)
            if (!string.IsNullOrWhiteSpace(request.Phone))
            {
                try
                {
                    var smsText = BloodBank.Application.Helpers.NotificationTemplates.SmsWelcome(displayName, request.Role);
                    await _notificationService.SendSmsAsync(request.Phone, smsText);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send welcome SMS to {Phone}", request.Phone);
                }
            }
        });

        return new AuthResponseDto(accessToken, refreshToken, DateTime.UtcNow.AddMinutes(15),
            userId, request.Email, request.Role);
    }
}
