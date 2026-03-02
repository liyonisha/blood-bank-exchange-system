using Microsoft.AspNetCore.SignalR;

namespace BloodBank.Infrastructure.Hubs;

public class BloodHubService
{
    private readonly IHubContext<BloodHub> _bloodHub;
    private readonly IHubContext<DonorHub> _donorHub;

    public BloodHubService(IHubContext<BloodHub> bloodHub, IHubContext<DonorHub> donorHub)
    {
        _bloodHub = bloodHub;
        _donorHub = donorHub;
    }

    public async Task SendShortageAlertToRegionAsync(string regionId, object payload)
        => await _bloodHub.Clients.Group($"region-{regionId}").SendAsync("ShortageAlert", payload);

    public async Task SendInventoryUpdateAsync(string hospitalId, object payload)
        => await _bloodHub.Clients.Group($"hospital-{hospitalId}").SendAsync("InventoryUpdate", payload);

    public async Task SendExchangeOfferReceivedAsync(string hospitalId, object payload)
        => await _bloodHub.Clients.Group($"hospital-{hospitalId}").SendAsync("ExchangeOfferReceived", payload);

    public async Task SendUnitRecallAlertAsync(string hospitalId, object payload)
        => await _bloodHub.Clients.Group($"hospital-{hospitalId}").SendAsync("UnitRecallAlert", payload);

    public async Task SendDonorAlertAsync(string donorId, object payload)
        => await _donorHub.Clients.Group($"donor-{donorId}").SendAsync("DonorAlert", payload);

    public async Task SendAppointmentReminderAsync(string donorId, object payload)
        => await _donorHub.Clients.Group($"donor-{donorId}").SendAsync("AppointmentReminder", payload);
}
