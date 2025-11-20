using Microsoft.EntityFrameworkCore;
using pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;
using pc27426u202323562.API.Contexts.Agency.Domain.Repositories;
using pc27426u202323562.API.Contexts.Shared.Infrastructure.Persistence.Configuration;
using pc27426u202323562.API.Contexts.Shared.Infrastructure.Repositories;

namespace pc27426u202323562.API.Contexts.Agency.Infrastructure.Persistence.Repositories;

public class AgentRepository(FinanSecureContext context)
    : BaseRepository<Agent>(context), IAgentRepository
{
    // Check for duplicate agent contact
    public async Task<bool> ExistsByContactAndCompanyAndRegionAsync(string firstName, string lastName,
        string companyName, string countryOrRegion)
    {
        return await context.Set<Agent>()
            .AnyAsync(a =>
                a.IsDeleted == 0 &&
                a.RepresentativeFirstName == firstName &&
                a.RepresentativeLastName == lastName &&
                a.CompanyName == companyName &&
                a.CountryOrRegion == countryOrRegion);
    }

    // Count agents using the same phone number within the company
    public async Task<int> CountByPhoneAndCompanyAsync(string contactPhone, string companyName)
    {
        return await context.Set<Agent>()
            .CountAsync(a =>
                a.IsDeleted == 0 &&
                a.ContactPhone.Value == contactPhone &&
                a.CompanyName == companyName);
    }

    // Count active agents for configurable region limit
    public async Task<int> CountActiveAgentsByCompanyAndRegionAsync(string companyName, string countryOrRegion)
    {
        return await context.Set<Agent>()
            .CountAsync(a =>
                a.IsDeleted == 0 &&
                a.CompanyName == companyName &&
                a.CountryOrRegion == countryOrRegion);
    }
}