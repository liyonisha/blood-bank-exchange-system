using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class CampRegistration : BaseEntity
{
    public Guid? DonorId { get; private set; }
    public Guid DonationCampId { get; private set; }
    public string RegisteredByName { get; private set; } = string.Empty;
    public string RegisteredByEmail { get; private set; } = string.Empty;
    public DateTime RegisteredAt { get; private set; } = DateTime.UtcNow;
    public CampRegistrationStatus Status { get; private set; } = CampRegistrationStatus.Registered;

    public Donor? Donor { get; private set; }
    public DonationCamp? DonationCamp { get; private set; }

    private CampRegistration() { }

    public static CampRegistration Create(Guid campId, string name, string email, Guid? donorId = null)
    {
        return new CampRegistration
        {
            DonationCampId = campId,
            RegisteredByName = name,
            RegisteredByEmail = email,
            DonorId = donorId
        };
    }

    public void MarkAttended() { Status = CampRegistrationStatus.Attended; SetUpdated(); }
    public void MarkNoShow() { Status = CampRegistrationStatus.NoShow; SetUpdated(); }
}
