namespace EventApp.Models.Exceptions;

/// <summary>Thrown when try booking more seats than available a domain validation rule.</summary>
/// <param name="message">A description failure. Contains booking and available seats count.</param>
public sealed class NoAvailableSeatsException(string message) : Exception(message);