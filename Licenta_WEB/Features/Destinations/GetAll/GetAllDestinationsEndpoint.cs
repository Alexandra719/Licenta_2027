namespace Licenta_WEB.Features.Destinations.GetAll;

public static class GetAllDestinationsEndpoint
{
    public static void MapGetAllDestinationsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/destinations", async (GetAllDestinationsHandler handler) =>
        {
            var destinations = await handler.Handle();

            return Results.Ok(destinations);
        });
    }
}