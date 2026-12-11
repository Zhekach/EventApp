using EventApp.Models;

namespace EventApp.Services;

public interface IBookingService
{
    public Task<Booking> CreateBookingAsync(Guid eventId);
    public Task<Booking?> GetBookingAsync(Guid bookingId);
}