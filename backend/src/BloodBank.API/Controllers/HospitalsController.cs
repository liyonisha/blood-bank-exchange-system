using BloodBank.Application.Features.BloodInventory.Queries;
using BloodBank.Application.Features.Hospitals.Commands;
using BloodBank.Application.Features.Hospitals.Queries;
using BloodBank.Application.Features.Regions.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Hospital management</summary>
[Authorize]
[Route("api/hospitals")]
public class HospitalsController : BaseApiController
{
    /// <summary>Get all hospitals</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetHospitalsQuery query)
        => Ok(await Mediator.Send(query));

    /// <summary>Get hospital by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await Mediator.Send(new GetHospitalByIdQuery(id)));

    /// <summary>Create a new hospital</summary>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateHospitalCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Update hospital</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateHospitalCommand command)
        => Ok(await Mediator.Send(command with { Id = id }));

    /// <summary>Delete hospital (soft delete)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteHospitalCommand(id));
        return NoContent();
    }

    /// <summary>Get hospital blood inventory</summary>
    [HttpGet("{id:guid}/inventory")]
    public async Task<IActionResult> GetInventory(Guid id)
        => Ok(await Mediator.Send(new GetHospitalInventoryQuery(id)));

    /// <summary>Get all regions (for dropdowns)</summary>
    [HttpGet("regions")]
    public async Task<IActionResult> GetRegions()
        => Ok(await Mediator.Send(new GetRegionsQuery()));
}
