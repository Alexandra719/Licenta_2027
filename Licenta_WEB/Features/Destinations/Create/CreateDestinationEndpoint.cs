using Microsoft.AspNetCore.Http.HttpResults;

namespace Licenta_WEB.Features.Destinations.Create;

public static class CreateDestinationEndpoint
{
    public static void MapCreateDestinationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/destinations", async (
            CreateDestinationRequest request,
            CreateDestinationHandler handler) =>
        {
            var id = await handler.Handle(request);

            return Results.Created($"/api/destinations/{id}", new { Id = id });
        });
    }
}