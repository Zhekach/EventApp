using System.Text.Json.Serialization;

namespace EventApp.Models;

//TODO refactor to record
public class Booking
{
    public Guid Id { get; }
    public Guid EventId { get; }
    public BookingStatus Status { get; private set; }
    public DateTime CreatedAt { get;}
    public DateTime? ProcessedAt { get; private set; }
    public int SeatsCount { get; }

    private Booking(Guid eventId, int seatsCount)
    {
        Id = Guid.NewGuid();
        EventId = eventId;
        Status = BookingStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        SeatsCount = seatsCount;
    }

    private Booking(Booking source, BookingStatus status, DateTime processedAt, int seatsCount)
    {
        Id = source.Id;
        EventId = source.EventId;
        CreatedAt = source.CreatedAt;
        Status = status;
        ProcessedAt = processedAt;
        SeatsCount = seatsCount;
    }

    public static Booking Create(Guid eventId, int seatsCount)
    {
        if(eventId == Guid.Empty)
            throw new ArgumentException("EventId cannot be empty", nameof(eventId));

        return new Booking(eventId, seatsCount);
    }

    public Booking Confirm()
    {
        return new Booking(this,BookingStatus.Confirmed, DateTime.UtcNow, SeatsCount);
    }

    public Booking Reject()
    {
        return new Booking(this,BookingStatus.Rejected, DateTime.UtcNow, SeatsCount);
    }
}

[JsonConverter(typeof(JsonStringEnumConverter<BookingStatus>))]
public enum BookingStatus
{
    Pending,
    Confirmed,
    Rejected
}
