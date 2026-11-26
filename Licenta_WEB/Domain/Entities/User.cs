namespace Licenta_WEB.Domain.Entities;
using Licenta_WEB.Domain.Enums;
public class User
{
    public Guid Id { get; set; }
    
    public string FirstName { get; set; } = string.Empty;
    
    public string LastName { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public UserRole role { get; set; }
    
    public DateTime CreatedAt { get; set; }

    public UserPreferences? Preferences { get; set; }

    public ICollection<Vacation> Vacations { get; set; } = new List<Vacation>();
}