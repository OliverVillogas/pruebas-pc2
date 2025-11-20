namespace pc27426u202323562.API.Contexts.Agency.Domain.Commands;

public record CreateAgentCommand(
    string RepresentativeFirstName,
    string RepresentativeLastName,
    string ContactPhone,
    string ContactEmail,
    string CompanyName,
    string City,
    string ProvinceOrState,
    string CountryOrRegion
);