using BloodBank.Domain.Common;

namespace BloodBank.Domain.Entities;

public class Region : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private readonly List<Hospital> _hospitals = new();
    public IReadOnlyCollection<Hospital> Hospitals => _hospitals.AsReadOnly();

    private Region() { }

    public static Region Create(string name, string? description = null)
    {
        return new Region
        {
            Name = name,
            Description = description
        };
    }

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
        SetUpdated();
    }
}
