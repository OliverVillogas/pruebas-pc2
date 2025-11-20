namespace pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Resources;

public record ContactNameResource(string FirstName, string LastName);

public record AgentResource(
    int Id,
    string AgentId,
    ContactNameResource ContactName,
    string ContactEmail,
    string ContactPhone,
    string CompanyName,
    string City,
    string ProvinceOrState,
    string CountryOrRegion
);