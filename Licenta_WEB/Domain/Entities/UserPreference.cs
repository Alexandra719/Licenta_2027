namespace Licenta_WEB.Domain.Entities;

public class UserPreferences
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }

    public List<Guid> PreferredCategories { get; set; } = new();

    public List<Guid> PreferredActivities { get; set; } = new();

    public List<string> PreferredDestinationTypes { get; set; } = new();

    public User User { get; set; } = null!;
}