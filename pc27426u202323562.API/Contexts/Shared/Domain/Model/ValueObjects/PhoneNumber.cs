using System.Text.RegularExpressions;
using pc27426u202323562.API.Contexts.Shared.Domain.Exceptions;

namespace pc27426u202323562.API.Contexts.Shared.Domain.Model.ValueObjects;

public record PhoneNumber
{
    private static readonly Regex PhoneRegex = new(
        @"^[\d\s\-\(\)]{7,20}$",
        RegexOptions.Compiled);

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidValueObjectException("Phone number cannot be empty.");

        if (!PhoneRegex.IsMatch(value))
            throw new InvalidValueObjectException($"Invalid phone number format: {value}");

        Value = value.Trim();
    }

    public string Value { get; init; }

    public override string ToString()
    {
        return Value;
    }
}