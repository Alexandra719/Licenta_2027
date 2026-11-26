namespace Licenta_WEB.Features.Destinations.GetById;

public static class GetDestinationByIdEndpoint
{
    public static void MapGetDestinationByIdEndpoint(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/destinations/{id:guid}", async (
            Guid id,
            GetDestinationByIdHandler handler) =>
        {
            var destination = await handler.Handle(id);

            if (destination == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(destination);
        });
    }
}