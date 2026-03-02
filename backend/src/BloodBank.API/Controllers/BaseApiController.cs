using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodBank.API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    protected string? CurrentUserRole => User.FindFirstValue(ClaimTypes.Role);
    protected Guid? CurrentHospitalId
    {
        get
        {
            var claim = User.FindFirstValue("HospitalId");
            return claim != null ? Guid.Parse(claim) : null;
        }
    }
}
