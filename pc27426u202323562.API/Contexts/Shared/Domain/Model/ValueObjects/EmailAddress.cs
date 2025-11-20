using System.Text.RegularExpressions;
using pc27426u202323562.API.Contexts.Shared.Domain.Exceptions;

namespace pc27426u202323562.API.Contexts.Shared.Domain.Model.ValueObjects;

public record EmailAddress
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public EmailAddress(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidValueObjectException("Email address cannot be empty.");

        if (!EmailRegex.IsMatch(value))
            throw new InvalidValueObjectException($"Invalid email format: {value}");

        Value = value.Trim().ToLower();
    }

    public string Value { get; init; }

    public override string ToString()
    {
        return Value;
    }
}