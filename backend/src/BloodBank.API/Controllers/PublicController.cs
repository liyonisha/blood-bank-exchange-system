using BloodBank.Application.Features.Public.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.API.Controllers;

/// <summary>Public endpoints (no authentication required)</summary>
[Route("api/public")]
public class PublicController : BaseApiController
{
    /// <summary>Get blood availability map by hospital/region</summary>
    [HttpGet("availability")]
    public async Task<IActionResult> GetAvailability()
        => Ok(await Mediator.Send(new GetPublicBloodAvailabilityQuery()));

    /// <summary>Emergency SOS blood request - triggers immediate donor alerts</summary>
    [HttpPost("sos")]
    public async Task<IActionResult> SosRequest([FromBody] SosBloodRequestCommand command)
    {
        var requestId = await Mediator.Send(command);
        return Ok(new { RequestId = requestId, Message = "SOS request submitted. Donors are being alerted." });
    }
}
