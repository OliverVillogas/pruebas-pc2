namespace pc27426u202323562.API.Contexts.Agency.Domain.Exceptions;

public class DuplicateAgentContactException : Exception
{
    public DuplicateAgentContactException(string fullName, string company, string region)
        : base($"Agent contact '{fullName}' for company '{company}' in region '{region}' already exists.")
    {
    }
}

public class PhoneLimitExceededException : Exception
{
    public PhoneLimitExceededException(string company, string phone, int limit)
        : base(
            $"The phone number '{phone}' has been used for more than {limit} agents in company '{company}'. Limit exceeded.")
    {
    }
}

public class RegionLimitExceededException : Exception
{
    public RegionLimitExceededException(string company, string region, int limit)
        : base($"The company '{company}' in region '{region}' has reached the maximum limit of {limit} active agents.")
    {
    }
}