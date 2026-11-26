using Microsoft.AspNetCore.Http.HttpResults;

namespace Licenta_WEB.Features.Destinations.Update;

public static class UpdateDestinationEndpoint
{
    public static void MapUpdateDestinationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/destinations/{id:guid}", async (
            Guid id,
            UpdateDestinationRequest request,
            UpdateDestinationHandler handler) =>
        {
            var result = await handler.Handle(id, request);

            if (!result)
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        });
    }
}