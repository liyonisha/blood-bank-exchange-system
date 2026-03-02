using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BloodBank.Infrastructure.Hubs;

[Authorize]
public class BloodHub : Hub
{
    public async Task JoinHospitalGroup(string hospitalId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"hospital-{hospitalId}");

    public async Task LeaveHospitalGroup(string hospitalId)
        => await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"hospital-{hospitalId}");

    public async Task JoinRegionGroup(string regionId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"region-{regionId}");

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
