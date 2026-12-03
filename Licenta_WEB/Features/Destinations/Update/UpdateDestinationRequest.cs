namespace Licenta_WEB.Features.Destinations.Update;

public record UpdateDestinationRequest(
    string Name,
    string Description,
    string Country,
    string City,
    string Address,
    double Latitude,
    double Longitude,
    bool IsHiddenGem,
    bool IsFamilyFriendly,
    Guid CategoryId
);