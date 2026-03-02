using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class DonorAlert : BaseEntity
{
    public Guid DonorId { get; private set; }
    public Guid BloodRequestId { get; private set; }
    public DateTime SentAt { get; private set; } = DateTime.UtcNow;
    public NotificationChannel Channel { get; private set; }
    public AlertResponse Response { get; private set; } = AlertResponse.Pending;
    public DateTime? RespondedAt { get; private set; }

    public Donor? Donor { get; private set; }
    public BloodRequest? BloodRequest { get; private set; }

    private DonorAlert() { }

    public static DonorAlert Create(Guid donorId, Guid bloodRequestId, NotificationChannel channel)
    {
        return new DonorAlert
        {
            DonorId = donorId,
            BloodRequestId = bloodRequestId,
            Channel = channel
        };
    }

    public void Respond(AlertResponse response)
    {
        Response = response;
        RespondedAt = DateTime.UtcNow;
        SetUpdated();
    }
}
