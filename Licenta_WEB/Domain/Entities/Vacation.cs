using Licenta_WEB.Domain.Enums;

namespace Licenta_WEB.Domain.Entities;

public class Vacation
{
    public Guid Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public DateTime StartDate { get; set; }
    
    public DateTime EndDate { get; set; }
    
    public VacationStatus Status { get; set; }
    
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public ICollection<VacationStop> Stops { get; set; } = new List<VacationStop>();
}