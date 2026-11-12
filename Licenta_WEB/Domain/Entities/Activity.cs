namespace Licenta_WEB.Domain.Entities;

public class Activity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DurationMinutes { get; set; }

    public string Difficulty { get; set; } = string.Empty;

    public Guid DestinationId { get; set; }

    public Destination Destination { get; set; } = null!;
}