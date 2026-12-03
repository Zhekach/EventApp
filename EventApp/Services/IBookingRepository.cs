using EventApp.Models;

namespace EventApp.Services;

public interface IBookingRepository
{
    public bool TryAdd(Booking booking);
    public bool TryGet(Guid id, out Booking? booking);
}