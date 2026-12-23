namespace EventApp.Models;

public record BookingInfo
{
    public Guid Id { get; }
    public Guid EventId { get; }
    public BookingStatus Status { get; }
    public DateTime CreatedAt { get; }
    public DateTime? ProcessedAt { get; }
    public int SeatsCount { get; }

    public BookingInfo(Booking booking)
    {
        Id = booking.Id;
        EventId = booking.EventId;
        Status = booking.Status;
        CreatedAt = booking.CreatedAt;
        ProcessedAt = booking.ProcessedAt;
        SeatsCount = booking.SeatsCount;
    }
}
