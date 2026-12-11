using EventApp.Models;

namespace EventApp.Services;

public interface IBookingService
{
    public Task<BookingInfo> CreateBookingAsync(Guid eventId);
    public Task<Booking?> GetBookingByIdAsync(Guid bookingId);
}