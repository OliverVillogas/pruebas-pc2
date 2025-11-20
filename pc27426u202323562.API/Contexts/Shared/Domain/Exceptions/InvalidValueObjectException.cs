namespace pc27426u202323562.API.Contexts.Shared.Domain.Exceptions;

public class InvalidValueObjectException : Exception
{
    public InvalidValueObjectException(string message) : base(message)
    {
    }
}