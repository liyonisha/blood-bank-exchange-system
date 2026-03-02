using BloodBank.Application.Features.DonationAppointments.Commands;
using BloodBank.Application.Features.DonationAppointments.Queries;
using BloodBank.Application.Features.DonorAlerts.Commands;
using BloodBank.Application.Features.Donors.Commands;
using BloodBank.Application.Features.Donors.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Donor self-service endpoints</summary>
[Authorize(Roles = "Donor")]
[Route("api/donors")]
public class DonorsController : BaseApiController
{
    /// <summary>Get donor profile</summary>
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
        => Ok(await Mediator.Send(new GetDonorProfileQuery(CurrentUserId!)));

    /// <summary>Update donor profile</summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateDonorProfileRequest request)
        => Ok(await Mediator.Send(new UpdateDonorProfileCommand(
            CurrentUserId!,
            request.FullName,
            request.Weight,
            request.Phone,
            request.Latitude,
            request.Longitude,
            request.PreferredChannel,
            request.OptedOutOfAlerts)));

    /// <summary>Get donor health passport</summary>
    [HttpGet("health-passport")]
    public async Task<IActionResult> GetHealthPassport()
        => Ok(await Mediator.Send(new GetDonorHealthPassportQuery(CurrentUserId!)));

    /// <summary>Get donor alerts</summary>
    [HttpGet("alerts")]
    public async Task<IActionResult> GetAlerts()
        => Ok(await Mediator.Send(new GetDonorAlertsQuery(CurrentUserId!)));

    /// <summary>Respond to a donor alert</summary>
    [HttpPut("alerts/{id:guid}/respond")]
    public async Task<IActionResult> RespondToAlert(Guid id, [FromBody] RespondToAlertRequest request)
        => Ok(await Mediator.Send(new RespondToAlertCommand(id, CurrentUserId!, request.Response)));

    /// <summary>Get donor appointments</summary>
    [HttpGet("appointments")]
    public async Task<IActionResult> GetAppointments()
        => Ok(await Mediator.Send(new GetDonorAppointmentsQuery(CurrentUserId!)));

    /// <summary>Book an appointment</summary>
    [HttpPost("appointments")]
    public async Task<IActionResult> BookAppointment([FromBody] BookAppointmentRequest request)
        => Ok(await Mediator.Send(new BookAppointmentCommand(
            CurrentUserId!, request.HospitalId, request.ScheduledAt, request.BloodRequestId)));

    /// <summary>Reschedule an appointment</summary>
    [HttpPut("appointments/{id:guid}")]
    public async Task<IActionResult> RescheduleAppointment(Guid id, [FromBody] RescheduleAppointmentRequest request)
        => Ok(await Mediator.Send(new RescheduleAppointmentCommand(
            id, CurrentUserId!, request.HospitalId, request.ScheduledAt)));

    /// <summary>Cancel an appointment</summary>
    [HttpDelete("appointments/{id:guid}")]
    public async Task<IActionResult> CancelAppointment(Guid id)
    {
        await Mediator.Send(new CancelAppointmentCommand(id, CurrentUserId!));
        return NoContent();
    }
}

public record RespondToAlertRequest(Domain.Enums.AlertResponse Response);

public record UpdateDonorProfileRequest(
    string FullName,
    double Weight,
    string Phone,
    double Latitude,
    double Longitude,
    BloodBank.Domain.Enums.NotificationChannel PreferredChannel,
    bool OptedOutOfAlerts);

public record BookAppointmentRequest(
    Guid HospitalId,
    DateTime ScheduledAt,
    Guid? BloodRequestId = null);

public record RescheduleAppointmentRequest(Guid HospitalId, DateTime ScheduledAt);
