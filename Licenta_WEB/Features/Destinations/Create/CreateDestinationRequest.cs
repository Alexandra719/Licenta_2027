namespace Licenta_WEB.Features.Destinations.Create;

public record CreateDestinationRequest(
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