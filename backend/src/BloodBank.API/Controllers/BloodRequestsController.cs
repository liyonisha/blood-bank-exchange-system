using BloodBank.Application.Features.BloodRequests.Commands;
using BloodBank.Application.Features.BloodRequests.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Blood request management</summary>
[Authorize]
[Route("api/blood-requests")]
public class BloodRequestsController : BaseApiController
{
    /// <summary>Get all active blood requests</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetBloodRequestsQuery query)
        => Ok(await Mediator.Send(query));

    /// <summary>Get blood request by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await Mediator.Send(new GetBloodRequestByIdQuery(id)));

    /// <summary>Create a blood request</summary>
    [HttpPost]
    [Authorize(Roles = "HospitalAdmin,Doctor,SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateBloodRequestCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Cancel a blood request</summary>
    [HttpPut("{id:guid}/cancel")]
    [Authorize(Roles = "HospitalAdmin,SuperAdmin")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await Mediator.Send(new CancelBloodRequestCommand(id, CurrentHospitalId!.Value));
        return NoContent();
    }

    /// <summary>Get exchange offers for a request</summary>
    [HttpGet("{id:guid}/offers")]
    public async Task<IActionResult> GetOffers(Guid id)
        => Ok(await Mediator.Send(new GetBloodRequestOffersQuery(id)));
}
