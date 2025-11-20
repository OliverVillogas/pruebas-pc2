namespace pc27426u202323562.API.Contexts.Agency.Domain.Model.ValueObjects;

public record FinanSecureAgentId
{
    public FinanSecureAgentId()
    {
        Value = Guid.NewGuid();
    }

    public FinanSecureAgentId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("FinanSecureAgentId cannot be empty.", nameof(value));
        Value = value;
    }

    public Guid Value { get; init; }

    public override string ToString()
    {
        return Value.ToString();
    }
}