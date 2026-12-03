namespace EventApp.Models;

public class Booking
{
    public Guid Id { get; }
    public Guid EventId { get; }
    public BookingStatus Status { get; private set; }
    public DateTime CreatedAt { get;}
    public DateTime? ProcessedAt { get; private set; }

    private Booking(Guid eventId)
    {
        Id = Guid.NewGuid();
        EventId = eventId;
        Status = BookingStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public static Booking Create(Guid eventId)
    {
        if(eventId == Guid.Empty)
            throw new ArgumentException("EventId cannot be empty", nameof(eventId));

        return new Booking(eventId);
    }
}

public enum BookingStatus
{
    Pending,
    Confirmed,
    Rejected
}