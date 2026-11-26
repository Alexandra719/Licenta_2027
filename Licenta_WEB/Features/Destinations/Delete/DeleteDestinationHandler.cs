using Licenta_WEB.Data;
using Microsoft.EntityFrameworkCore;

namespace Licenta_WEB.Features.Destinations.Delete;

public class DeleteDestinationHandler
{
    private readonly ApplicationDbContext _dbContext;

    public DeleteDestinationHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(Guid id)
    {
        var destination = await _dbContext.Destinations
            .FirstOrDefaultAsync(d => d.Id == id);

        if (destination == null)
        {
            return false;
        }

        _dbContext.Destinations.Remove(destination);

        await _dbContext.SaveChangesAsync();

        return true;
    }
}