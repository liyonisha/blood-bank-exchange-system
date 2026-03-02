using BloodBank.Domain.Enums;
using BloodBank.Domain.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace BloodBank.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IConfiguration _config;
    private readonly ILogger<NotificationService> _logger;

    // ── Email settings ─────────────────────────────────────────────────────────
    private string SmtpHost      => _config["Email:SmtpHost"]    ?? "smtp.gmail.com";
    private int    SmtpPort      => int.Parse(_config["Email:SmtpPort"] ?? "587");
    private bool   SmtpUseSsl    => bool.Parse(_config["Email:UseSsl"]  ?? "false");
    private string SmtpUser      => _config["Email:Username"]    ?? "";
    private string SmtpPass      => _config["Email:Password"]    ?? "";
    private string FromName      => _config["Email:FromName"]    ?? "BloodBank System";
    private string FromAddress   => _config["Email:FromAddress"] ?? SmtpUser;

    // ── SMS settings ───────────────────────────────────────────────────────────
    private string TwilioSid     => _config["Sms:AccountSid"]  ?? "";
    private string TwilioToken   => _config["Sms:AuthToken"]   ?? "";
    private string TwilioFrom    => _config["Sms:FromNumber"]  ?? "";
    private bool   SmsEnabled    => bool.Parse(_config["Sms:Enabled"] ?? "false");

    public NotificationService(IConfiguration config, ILogger<NotificationService> logger)
    {
        _config = config;
        _logger = logger;
    }

    // ── Email ──────────────────────────────────────────────────────────────────
    public async Task SendEmailAsync(string to, string subject, string body,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(SmtpUser) || SmtpUser.Contains("YOUR_"))
        {
            _logger.LogWarning("Email not configured. Skipping email to {To} | Subject: {Subject}", to, subject);
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(FromName, FromAddress));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(SmtpHost, SmtpPort,
                SmtpUseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls,
                cancellationToken);
            await client.AuthenticateAsync(SmtpUser, SmtpPass, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("Email sent to {To} | Subject: {Subject}", to, subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To} | Subject: {Subject}", to, subject);
        }
    }

    // ── SMS ────────────────────────────────────────────────────────────────────
    public async Task SendSmsAsync(string phoneNumber, string message,
        CancellationToken cancellationToken = default)
    {
        if (!SmsEnabled || string.IsNullOrWhiteSpace(TwilioSid) || TwilioSid.Contains("YOUR_"))
        {
            _logger.LogWarning("SMS not configured or disabled. Skipping SMS to {Phone}", phoneNumber);
            return;
        }

        try
        {
            TwilioClient.Init(TwilioSid, TwilioToken);

            var result = await MessageResource.CreateAsync(
                to:   new PhoneNumber(phoneNumber),
                from: new PhoneNumber(TwilioFrom),
                body: message);

            _logger.LogInformation("SMS sent to {Phone} | SID: {Sid}", phoneNumber, result.Sid);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMS to {Phone}", phoneNumber);
        }
    }

    // ── Push (SignalR — real-time in-browser) ──────────────────────────────────
    public Task SendPushAsync(string userId, string title, string body,
        CancellationToken cancellationToken = default)
    {
        // Push is handled by SignalR hubs (BloodHub / DonorHub) separately
        _logger.LogInformation("PUSH → {UserId} | {Title}", userId, title);
        return Task.CompletedTask;
    }

    // ── Unified dispatcher ─────────────────────────────────────────────────────
    public async Task SendAsync(string? userId, string recipientContact,
        NotificationChannel channel, string subject, string body,
        CancellationToken cancellationToken = default)
    {
        switch (channel)
        {
            case NotificationChannel.Email:
                await SendEmailAsync(recipientContact, subject, body, cancellationToken);
                break;

            case NotificationChannel.SMS:
                await SendSmsAsync(recipientContact, $"{subject}: {StripHtml(body)}", cancellationToken);
                break;

            case NotificationChannel.Push:
                if (userId != null)
                    await SendPushAsync(userId, subject, StripHtml(body), cancellationToken);
                break;
        }
    }

    private static string StripHtml(string html) =>
        System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", string.Empty).Trim();
}
