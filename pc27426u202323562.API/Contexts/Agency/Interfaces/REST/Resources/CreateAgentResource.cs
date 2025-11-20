namespace pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Resources;

public record CreateAgentResource(
    string RepresentativeFirstName,
    string RepresentativeLastName,
    string ContactPhone,
    string ContactEmail,
    string CompanyName,
    string City,
    string ProvinceOrState,
    string CountryOrRegion
);