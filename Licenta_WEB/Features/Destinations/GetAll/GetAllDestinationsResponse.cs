namespace Licenta_WEB.Features.Destinations.GetAll;

public record GetAllDestinationsResponse(
    Guid Id,
    string Name,
    string Description,
    string Country,
    string City,
    string Address,
    double Latitude,
    double Longitude,
    bool IsHiddenGem,
    bool IsFamilyFriendly,
    Guid CategoryId,
    string CategoryName
);