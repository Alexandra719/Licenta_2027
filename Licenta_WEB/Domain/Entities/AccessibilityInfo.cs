namespace Licenta_WEB.Domain.Entities;

public class AccessibilityInfo
{
    public Guid Id { get; set; }

    public bool WheelChairAccess { get; set; }

    public bool HasRamp { get; set; }

    public bool AccessibleRestroom { get; set; }

    public string AdditionalDetails { get; set; } = string.Empty;

    public Guid DestinationId { get; set; }

    public Destination Destination { get; set; } = null!;
}