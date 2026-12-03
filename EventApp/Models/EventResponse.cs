namespace EventApp.Models;

public record EventResponse (Guid Id, string Title, DateTime StartAt, DateTime EndAt, string Description);