using BloodBank.Application.Features.BloodTransfers.Commands;
using BloodBank.Application.Features.BloodTransfers.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Blood transfer management</summary>
[Authorize]
[Route("api/transfers")]
public class TransfersController : BaseApiController
{
    /// <summary>Get transfers (filter by hospital optional)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetTransfersQuery query)
        => Ok(await Mediator.Send(query));

    /// <summary>Confirm cross-match for a transfer</summary>
    [HttpPost("{id:guid}/confirm-crossmatch")]
    [Authorize(Roles = "HospitalAdmin,Doctor")]
    public async Task<IActionResult> ConfirmCrossMatch(Guid id)
        => Ok(await Mediator.Send(new ConfirmCrossMatchCommand(id, CurrentHospitalId!.Value)));
}
