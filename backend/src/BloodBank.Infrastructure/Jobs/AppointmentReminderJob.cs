using BloodBank.Application.Helpers;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using BloodBank.Infrastructure.Hubs;
using Microsoft.Extensions.Logging;

namespace BloodBank.Infrastructure.Jobs;

public class AppointmentReminderJob
{
    private readonly IRepository<DonationAppointment> _appointmentRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IIdentityService _identityService;
    private readonly INotificationService _notificationService;
    private readonly BloodHubService _hubService;
    private readonly ILogger<AppointmentReminderJob> _logger;

    public AppointmentReminderJob(
        IRepository<DonationAppointment> appointmentRepo,
        IDonorRepository donorRepo,
        IRepository<Hospital> hospitalRepo,
        IIdentityService identityService,
        INotificationService notificationService,
        BloodHubService hubService,
        ILogger<AppointmentReminderJob> logger)
    {
        _appointmentRepo = appointmentRepo;
        _donorRepo = donorRepo;
        _hospitalRepo = hospitalRepo;
        _identityService = identityService;
        _notificationService = notificationService;
        _hubService = hubService;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        var tomorrow = DateTime.UtcNow.AddDays(1);
        var dayAfter  = DateTime.UtcNow.AddDays(2);

        var upcoming = await _appointmentRepo.FindAsync(
            a => a.Status == AppointmentStatus.Booked
              && a.ScheduledAt >= tomorrow
              && a.ScheduledAt <  dayAfter);

        foreach (var appointment in upcoming)
        {
            _logger.LogInformation("Processing reminder for appointment {Id}", appointment.Id);

            // ── 1. SignalR real-time push ──────────────────────────────────────
            await _hubService.SendAppointmentReminderAsync(
                appointment.DonorId.ToString(),
                new { appointment.Id, appointment.ScheduledAt, appointment.HospitalId });

            // ── 2. Email / SMS ─────────────────────────────────────────────────
            try
            {
                var donor   = await _donorRepo.GetByIdAsync(appointment.DonorId, CancellationToken.None);
                var hospital = await _hospitalRepo.GetByIdAsync(appointment.HospitalId, CancellationToken.None);

                if (donor == null) continue;

                var hospitalName = hospital?.Name ?? "the hospital";
                var dateTimeStr  = appointment.ScheduledAt.ToString("dddd, dd MMMM yyyy 'at' HH:mm UTC");

                var userInfo = await _identityService.GetUserInfoAsync(donor.UserId);

                // Email reminder
                if (!string.IsNullOrWhiteSpace(userInfo.Email))
                {
                    var emailBody = NotificationTemplates.AppointmentReminder(
                        donor.FullName, hospitalName, dateTimeStr);
                    await _notificationService.SendEmailAsync(
                        userInfo.Email,
                        "Reminder: Your donation appointment is tomorrow – BloodBank",
                        emailBody);
                }

                // SMS reminder (only for donors who prefer SMS)
                if (donor.PreferredNotificationChannel == NotificationChannel.SMS
                    && !string.IsNullOrWhiteSpace(donor.Phone))
                {
                    var smsText = NotificationTemplates.SmsAppointmentReminder(
                        donor.FullName, hospitalName, dateTimeStr);
                    await _notificationService.SendSmsAsync(donor.Phone, smsText);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send reminder for appointment {Id}", appointment.Id);
            }
        }
    }
}
