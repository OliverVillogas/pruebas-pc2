using pc27426u202323562.API.Contexts.Agency.Domain.Model.ValueObjects;
using pc27426u202323562.API.Contexts.Shared.Domain.Model.Entities;
using pc27426u202323562.API.Contexts.Shared.Domain.Model.ValueObjects;

namespace pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;

/// <summary>
///     The Agent Aggregate Root.
/// </summary>
/// <remarks>
///     Author: Oliver Villogas Medina
/// </remarks>
public class Agent : BaseEntity
{
    protected Agent()
    {
        RepresentativeFirstName = null!;
        RepresentativeLastName = null!;
        CompanyName = null!;
        City = null!;
        CountryOrRegion = null!;
        ContactPhone = null!;
        ContactEmail = null!;
        AgentId = null!;
    }

    public Agent(string firstName, string lastName, PhoneNumber phone, EmailAddress email, string company, string city,
        string country, string? province = null)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("Representative first name is required.");
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Representative last name is required.");
        if (string.IsNullOrWhiteSpace(company)) throw new ArgumentException("Company name is required.");
        if (string.IsNullOrWhiteSpace(city)) throw new ArgumentException("City is required.");
        if (string.IsNullOrWhiteSpace(country)) throw new ArgumentException("Country or region is required.");

        ContactPhone = phone ?? throw new ArgumentNullException(nameof(phone));
        ContactEmail = email ?? throw new ArgumentNullException(nameof(email));

        AgentId = new FinanSecureAgentId();
        RepresentativeFirstName = firstName;
        RepresentativeLastName = lastName;
        CompanyName = company;
        City = city;
        ProvinceOrState = province;
        CountryOrRegion = country;
    }

    public FinanSecureAgentId AgentId { get; private set; }
    public string RepresentativeFirstName { get; private set; }
    public string RepresentativeLastName { get; private set; }
    public PhoneNumber ContactPhone { get; private set; }
    public EmailAddress ContactEmail { get; private set; }
    public string CompanyName { get; private set; }
    public string City { get; private set; }
    public string? ProvinceOrState { get; private set; }
    public string CountryOrRegion { get; private set; }
}