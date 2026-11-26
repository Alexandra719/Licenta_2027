namespace Licenta_WEB.Domain.Entities;

public class VacationStop
{
    public Guid Id { get; set; }
    
    public int Order { get; set; }
    
    public DateTime VisitDate { get; set; }

    public string Notes { get; set; } = string.Empty;
    
    public Guid VacationId { get; set; }

    public Vacation Vacation { get; set; } = null!;

    public Guid DestinationId { get; set; }

    public Destination Destination { get; set; } = null!;
}