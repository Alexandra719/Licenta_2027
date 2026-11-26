using Licenta_WEB.Data;
using Licenta_WEB.Domain.Entities;

namespace Licenta_WEB.Features.Destinations.Create;

public class CreateDestinationHandler
{
    private readonly ApplicationDbContext _dbContext;

    public CreateDestinationHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(CreateDestinationRequest request)
    {
        var destination = new Destination
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Country = request.Country,
            City = request.City,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsHiddenGem = request.IsHiddenGem,
            IsFamilyFriendly = request.IsFamilyFriendly,
            CategoryId = request.CategoryId
        };

        _dbContext.Destinations.Add(destination);

        await _dbContext.SaveChangesAsync();

        return destination.Id;
    }
}