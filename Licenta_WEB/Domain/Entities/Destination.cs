namespace Licenta_WEB.Domain.Entities;

public class Destination
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public bool IsHiddenGem { get; set; }

    public bool IsFamilyFriendly { get; set; }

    public Guid CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public ICollection<Activity> Activities { get; set; } = new List<Activity>();

    public AccessibilityInfo? AccessibilityInfo { get; set; }

    public ICollection<VacationStop> VacationStops { get; set; } = new List<VacationStop>();
}