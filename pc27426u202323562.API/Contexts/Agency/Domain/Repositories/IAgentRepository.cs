using pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;
using pc27426u202323562.API.Contexts.Shared.Domain.Repositories;

namespace pc27426u202323562.API.Contexts.Agency.Domain.Repositories;

public interface IAgentRepository : IBaseRepository<Agent>
{
    Task<bool> ExistsByContactAndCompanyAndRegionAsync(string firstName, string lastName, string companyName,
        string countryOrRegion);

    Task<int> CountByPhoneAndCompanyAsync(string contactPhone, string companyName);

    Task<int> CountActiveAgentsByCompanyAndRegionAsync(string companyName, string countryOrRegion);
}