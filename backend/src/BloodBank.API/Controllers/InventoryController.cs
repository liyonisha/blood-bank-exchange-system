using BloodBank.Application.Features.BloodInventory.Commands;
using BloodBank.Application.Features.BloodInventory.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Blood inventory management</summary>
[Authorize(Roles = "HospitalAdmin,SuperAdmin")]
[Route("api/inventory")]
public class InventoryController : BaseApiController
{
    /// <summary>Get inventory for a hospital</summary>
    [HttpGet("{hospitalId:guid}")]
    public async Task<IActionResult> GetInventory(Guid hospitalId)
        => Ok(await Mediator.Send(new GetHospitalInventoryQuery(hospitalId)));

    /// <summary>Update inventory units</summary>
    [HttpPut("{hospitalId:guid}/bloodtype/{bloodType}/component/{componentType}")]
    public async Task<IActionResult> UpdateInventory(Guid hospitalId, string bloodType, string componentType,
        [FromBody] UpdateInventoryRequest request)
    {
        if (!Enum.TryParse<Domain.Enums.BloodType>(bloodType, out var bt)) return BadRequest("Invalid blood type.");
        if (!Enum.TryParse<Domain.Enums.ComponentType>(componentType, out var ct)) return BadRequest("Invalid component type.");

        return Ok(await Mediator.Send(new UpdateInventoryCommand(hospitalId, bt, ct, request.UnitsToAdd, request.NewThreshold)));
    }

    /// <summary>Add a traced blood unit</summary>
    [HttpPost("{hospitalId:guid}/units")]
    public async Task<IActionResult> AddBloodUnit(Guid hospitalId, [FromBody] AddBloodUnitCommand command)
        => Ok(await Mediator.Send(command with { HospitalId = hospitalId }));

    /// <summary>Update blood unit status</summary>
    [HttpPut("units/{unitId:guid}/status")]
    public async Task<IActionResult> UpdateUnitStatus(Guid unitId, [FromBody] UpdateUnitStatusRequest request)
        => Ok(await Mediator.Send(new UpdateBloodUnitStatusCommand(unitId, request.NewStatus)));
}

public record UpdateInventoryRequest(int UnitsToAdd, int? NewThreshold = null);
public record UpdateUnitStatusRequest(Domain.Enums.BloodUnitStatus NewStatus);
