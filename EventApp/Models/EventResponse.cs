namespace EventApp.Models;

public record EventResponse (Guid Id, string Title, DateTime StartAt, DateTime EndAt, 
    int TotalSeats, int AvailableSeats, string Description);