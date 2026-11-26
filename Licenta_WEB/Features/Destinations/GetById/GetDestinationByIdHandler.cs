using Licenta_WEB.Data;
using Microsoft.EntityFrameworkCore;

namespace Licenta_WEB.Features.Destinations.GetById;

public class GetDestinationByIdHandler
{
    private readonly ApplicationDbContext _dbContext;

    public GetDestinationByIdHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetDestinationByIdResponse?> Handle(Guid id)
    {
        return await _dbContext.Destinations
            .Where(d => d.Id == id)
            .Select(d => new GetDestinationByIdResponse(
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
            .FirstOrDefaultAsync();
    }
}