namespace Licenta_WEB.Domain.Entities;

public class Recommendation
{
    public Guid Id { get; set; }

    public double Score { get; set; }

    public string Reason { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public Guid DestinationId { get; set; }

    public Destination Destination { get; set; } = null!;
}