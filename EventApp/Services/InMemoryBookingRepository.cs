using System.Collections.Concurrent;
using EventApp.Models;

namespace EventApp.Services;

public class InMemoryBookingRepository : IBookingRepository
{
    private readonly ConcurrentDictionary<Guid, Booking> _dictionary = new();
    
    public bool TryAdd(Booking booking)
    {
        return _dictionary.TryAdd(booking.EventId, booking);
    }

    public bool TryGet(Guid id, out Booking? booking)
    {
        return _dictionary.TryGetValue(id, out booking);
    }
}