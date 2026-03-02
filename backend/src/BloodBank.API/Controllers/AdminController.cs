using BloodBank.Application.Features.Admin.Queries;
using BloodBank.Application.Features.DonationAppointments.Commands;
using BloodBank.Application.Features.Donors.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Admin-only system management endpoints</summary>
[Authorize(Roles = "SuperAdmin")]
[Route("api/admin")]
public class AdminController : BaseApiController
{
    /// <summary>Get audit logs</summary>
    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs([FromQuery] GetAuditLogsQuery query)
        => Ok(await Mediator.Send(query));

    /// <summary>Get system-wide dashboard stats</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
        => Ok(await Mediator.Send(new GetSystemDashboardQuery()));

    /// <summary>Get all donors (admin view)</summary>
    [HttpGet("donors")]
    public async Task<IActionResult> GetDonors([FromQuery] GetAllDonorsQuery query)
        => Ok(await Mediator.Send(query));

    /// <summary>Complete a donation appointment (hospital staff)</summary>
    [HttpPost("appointments/{id:guid}/complete")]
    [Authorize(Roles = "HospitalAdmin,Doctor,SuperAdmin")]
    public async Task<IActionResult> CompleteAppointment(Guid id, [FromBody] CompleteAppointmentCommand command)
        => Ok(await Mediator.Send(command with { AppointmentId = id }));
}
