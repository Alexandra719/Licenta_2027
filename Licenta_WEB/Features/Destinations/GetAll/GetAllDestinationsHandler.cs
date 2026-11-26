using Licenta_WEB.Data;
using Microsoft.EntityFrameworkCore;

namespace Licenta_WEB.Features.Destinations.GetAll;

public class GetAllDestinationsHandler
{
    private readonly ApplicationDbContext _dbContext;

    public GetAllDestinationsHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<GetAllDestinationsResponse>> Handle()
    {
        return await _dbContext.Destinations
            .Select(d => new GetAllDestinationsResponse(
                d.Id,
                d.Name,
                d.Description,
                d.Country,
                d.City,
                d.Address,
                d.Latitude,
                d.Longitude,
                d.IsHiddenGem,
                d.IsFamilyFriendly,
                d.CategoryId,
                d.Category.Name
            ))
            .ToListAsync();
    }
}