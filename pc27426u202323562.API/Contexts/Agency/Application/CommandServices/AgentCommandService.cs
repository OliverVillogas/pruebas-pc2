using pc27426u202323562.API.Contexts.Agency.Domain.Commands;
using pc27426u202323562.API.Contexts.Agency.Domain.Exceptions;
using pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;
using pc27426u202323562.API.Contexts.Agency.Domain.Repositories;
using pc27426u202323562.API.Contexts.Agency.Domain.Services;
using pc27426u202323562.API.Contexts.Shared.Domain.Exceptions;
using pc27426u202323562.API.Contexts.Shared.Domain.Model.ValueObjects;
using pc27426u202323562.API.Contexts.Shared.Domain.Repositories;

namespace pc27426u202323562.API.Contexts.Agency.Application.CommandServices;

public class AgentCommandService(
    IAgentRepository agentRepository,
    IUnitOfWork unitOfWork,
    IConfiguration configuration) : IAgentCommandService
{
    private const int FixedPhoneLimit = 3;
    private const string RegionLimitKey = "AgentLimits:MaxAgentsPerRegion";

    public async Task<Agent> Handle(CreateAgentCommand command)
    {
        PhoneNumber phone;
        EmailAddress email;
        try
        {
            // Validation (Phone and Email Format)
            phone = new PhoneNumber(command.ContactPhone);
            email = new EmailAddress(command.ContactEmail);
        }
        catch (InvalidValueObjectException ex)
        {
            throw new ArgumentException(ex.Message);
        }

        // Uniqueness Check (First/Last Name + Company + Region)
        var isDuplicateContact = await agentRepository.ExistsByContactAndCompanyAndRegionAsync(
            command.RepresentativeFirstName,
            command.RepresentativeLastName,
            command.CompanyName,
            command.CountryOrRegion);

        if (isDuplicateContact)
            throw new DuplicateAgentContactException(
                $"{command.RepresentativeFirstName} {command.RepresentativeLastName}",
                command.CompanyName,
                command.CountryOrRegion);

        // Phone Limit Check (Fixed limit: 3 agents per phone per company)
        var phoneUsageCount = await agentRepository.CountByPhoneAndCompanyAsync(
            phone.Value,
            command.CompanyName);

        if (phoneUsageCount >= FixedPhoneLimit)
            throw new PhoneLimitExceededException(
                command.CompanyName,
                phone.Value,
                FixedPhoneLimit);

        // Regional Limit Check (Configurable limit from appsettings.json)
        var maxRegionLimit = configuration.GetValue(RegionLimitKey, 50);

        var activeAgentCount = await agentRepository.CountActiveAgentsByCompanyAndRegionAsync(
            command.CompanyName,
            command.CountryOrRegion);

        if (activeAgentCount >= maxRegionLimit)
            throw new RegionLimitExceededException(
                command.CompanyName,
                command.CountryOrRegion,
                maxRegionLimit);

        var agent = new Agent(
            command.RepresentativeFirstName,
            command.RepresentativeLastName,
            phone,
            email,
            command.CompanyName,
            command.City,
            command.CountryOrRegion,
            command.ProvinceOrState
        );

        await agentRepository.AddAsync(agent);
        await unitOfWork.CompleteAsync();

        return agent;
    }
}