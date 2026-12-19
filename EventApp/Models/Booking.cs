using System.Text.Json.Serialization;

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

    private Booking(Booking source, BookingStatus status, DateTime processedAt)
    {
        Id = source.Id;
        EventId = source.EventId;
        CreatedAt = source.CreatedAt;
        Status = status;
        ProcessedAt = processedAt;
    }

    public static Booking Create(Guid eventId)
    {
        if(eventId == Guid.Empty)
            throw new ArgumentException("EventId cannot be empty", nameof(eventId));

        return new Booking(eventId);
    }

    public Booking Confirm()
    {
        return new Booking(this,BookingStatus.Confirmed, DateTime.UtcNow);
    }

    public Booking Reject()
    {
        return new Booking(this,BookingStatus.Rejected, DateTime.UtcNow);
    }
}

[JsonConverter(typeof(JsonStringEnumConverter<BookingStatus>))]
public enum BookingStatus
{
    Pending,
    Confirmed,
    Rejected
}
