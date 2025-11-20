using pc27426u202323562.API.Contexts.Agency.Domain.Commands;
using pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Resources;

namespace pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Transform;

public static class CreateAgentCommandFromResourceAssembler
{
    public static CreateAgentCommand ToCommandFromResource(CreateAgentResource resource)
    {
        return new CreateAgentCommand(
            resource.RepresentativeFirstName,
            resource.RepresentativeLastName,
            resource.ContactPhone,
            resource.ContactEmail,
            resource.CompanyName,
            resource.City,
            resource.ProvinceOrState,
            resource.CountryOrRegion
        );
    }
}