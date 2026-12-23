namespace EventApp.Models.Exceptions;

/// <summary>Thrown when event data violates a domain validation rule.</summary>
/// <param name="message">A description of the validation failure.</param>
/// <param name="paramName">The invalid parameter.</param>
public sealed class EventValidationException(string message, string paramName)
    : ArgumentException(message, paramName)
{
}
