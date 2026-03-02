using BloodBank.Application.Features.DonationCamps.Commands;
using BloodBank.Application.Features.DonationCamps.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Donation camp management</summary>
[Route("api/camps")]
public class CampsController : BaseApiController
{
    /// <summary>Get all donation camps (public)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetCampsQuery query)
        => Ok(await Mediator.Send(query));

    /// <summary>Create a donation camp</summary>
    [HttpPost]
    [Authorize(Roles = "HospitalAdmin,SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateDonationCampCommand command)
        => Ok(await Mediator.Send(command));

    /// <summary>Register for a camp (public or authenticated)</summary>
    [HttpPost("{id:guid}/register")]
    public async Task<IActionResult> Register(Guid id, [FromBody] RegisterForCampRequest request)
    {
        var registrationId = await Mediator.Send(
            new RegisterForCampCommand(id, request.Name, request.Email, CurrentUserId));
        return Ok(new { RegistrationId = registrationId });
    }
}

public record RegisterForCampRequest(string Name, string Email);
