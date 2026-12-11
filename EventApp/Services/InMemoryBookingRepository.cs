using System.Collections.Concurrent;
using EventApp.Models;

namespace EventApp.Services;

public class InMemoryBookingRepository : IBookingRepository
{
    private readonly ConcurrentDictionary<Guid, Booking> _dictionary = new();
    private readonly ConcurrentQueue<Guid> _queue = new();

    public bool TryAdd(Booking booking)
    {
        var result = _dictionary.TryAdd(booking.Id, booking);
        
        if(result == false)
            return false;
        
        _queue.Enqueue(booking.Id);

        return result;
    }

    public bool TryGet(Guid id, out Booking? booking)
    {
        return _dictionary.TryGetValue(id, out booking);
    }

    public bool TryDequeue(out Booking? booking)
    {
        if (_queue.TryDequeue(out var bookingId) == false)
        {
            booking = null;
            return false;
        }

        return _dictionary.TryGetValue(bookingId, out booking);
    }

    public bool TryConfirm(Guid id, out Booking? confirmedBooking)
    {
        confirmedBooking = null;
        
        if(_dictionary.TryGetValue(id, out var booking) == false || 
           booking.Status != BookingStatus.Pending)
            return false;
        
        
        var updatedBooking = booking.Confirm();

        if (_dictionary.TryUpdate(id, updatedBooking, booking) == false)
            return false;
        
        confirmedBooking = updatedBooking;
        return true;
    }

    public bool TryReject(Guid id, out Booking? rejectedBooking)
    {
        rejectedBooking = null;

        if (_dictionary.TryGetValue(id, out var booking) == false ||
            booking.Status != BookingStatus.Pending)
            return false;

        var updatedBooking = booking.Reject();
        
        if(_dictionary.TryUpdate(id, updatedBooking, booking) == false)
            return false;
        
        rejectedBooking = updatedBooking;
        return true;
    }
}