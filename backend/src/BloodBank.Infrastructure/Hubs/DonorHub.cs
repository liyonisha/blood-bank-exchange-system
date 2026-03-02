using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BloodBank.Infrastructure.Hubs;

[Authorize(Roles = "Donor")]
public class DonorHub : Hub
{
    public async Task JoinDonorGroup(string donorId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"donor-{donorId}");
}
