using BloodBank.Application.Features.BloodExchangeOffers.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Blood exchange offer management</summary>
[Authorize(Roles = "HospitalAdmin,SuperAdmin")]
[Route("api/offers")]
public class OffersController : BaseApiController
{
    /// <summary>Submit an exchange offer for a blood request</summary>
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmitExchangeOfferCommand command)
        => Ok(await Mediator.Send(command));

    /// <summary>Accept an exchange offer</summary>
    [HttpPut("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id)
        => Ok(await Mediator.Send(new AcceptExchangeOfferCommand(id, CurrentHospitalId!.Value)));

    /// <summary>Reject an exchange offer</summary>
    [HttpPut("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id)
    {
        await Mediator.Send(new RejectExchangeOfferCommand(id, CurrentHospitalId!.Value));
        return NoContent();
    }
}
