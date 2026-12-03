using Licenta_WEB.Data;
using Licenta_WEB.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Licenta_WEB.Features.Destinations.Update;

public class UpdateDestinationHandler
{
    private readonly ApplicationDbContext _dbContext;

    public UpdateDestinationHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(Guid id, UpdateDestinationRequest request)
    {
        var destination = await _dbContext.Destinations
            .FirstOrDefaultAsync(d => d.Id == id);

        if (destination == null)
        {
            return false;
        }

        destination.Name = request.Name;
        destination.Description = request.Description;
        destination.Country = request.Country;
        destination.City = request.City;
        destination.Address = request.Address;
        destination.Latitude = request.Latitude;
        destination.Longitude = request.Longitude;
        destination.IsHiddenGem = request.IsHiddenGem;
        destination.IsFamilyFriendly = request.IsFamilyFriendly;
        destination.CategoryId = request.CategoryId;

        await _dbContext.SaveChangesAsync();

        return true;
    }
}