using BloodBank.Domain.Common;
using BloodBank.Domain.Enums;

namespace BloodBank.Domain.Entities;

public class BloodCompatibility : BaseEntity
{
    public BloodType DonorBloodType { get; private set; }
    public BloodType RecipientBloodType { get; private set; }
    public bool IsCompatible { get; private set; }

    private BloodCompatibility() { }

    public static BloodCompatibility Create(BloodType donor, BloodType recipient, bool compatible)
    {
        return new BloodCompatibility
        {
            DonorBloodType = donor,
            RecipientBloodType = recipient,
            IsCompatible = compatible
        };
    }
}
