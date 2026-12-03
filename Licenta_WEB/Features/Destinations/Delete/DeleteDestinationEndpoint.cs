using Microsoft.AspNetCore.Mvc;

namespace Licenta_WEB.Features.Destinations.Delete;

public static class DeleteDestinationEndpoint
{
    public static void MapDeleteDestinationEndpoint(
        this IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/destinations/{id:guid}", async (
            Guid id,
            [FromServices] DeleteDestinationHandler handler) =>
        {
            var deleted = await handler.Handle(id);

            if (!deleted)
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        });
    }
}