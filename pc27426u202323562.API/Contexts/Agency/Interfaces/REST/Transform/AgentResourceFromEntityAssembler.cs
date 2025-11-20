using pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;
using pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Resources;

namespace pc27426u202323562.API.Contexts.Agency.Interfaces.REST.Transform;

public static class AgentResourceFromEntityAssembler
{
    public static AgentResource ToResourceFromEntity(Agent entity)
    {
        return new AgentResource(
            entity.Id,
            entity.AgentId.ToString(),
            new ContactNameResource(entity.RepresentativeFirstName, entity.RepresentativeLastName),
            entity.ContactEmail.ToString(),
            entity.ContactPhone.ToString(),
            entity.CompanyName,
            entity.City,
            entity.ProvinceOrState ?? string.Empty,
            entity.CountryOrRegion
        );
    }
}