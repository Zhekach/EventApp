using EventApp.Models;

namespace EventApp.Services;

public class BookingService(IBookingRepository repository) : IBookingService
{
    private readonly IBookingRepository _repository = repository;

    public Task<BookingInfo> CreateBookingAsync(Guid eventId)
    {
        var newBooking = Booking.Create(eventId);
        if (_repository.TryAdd(newBooking) == false)
            throw new InvalidOperationException("не удалось сохранить бронирование");
        
        return Task.FromResult(new BookingInfo(newBooking));
    }

    public Task<Booking?> GetBookingAsync(Guid bookingId)
    {
        _repository.TryGet(bookingId, out var booking);
        
        return Task.FromResult(booking);
    }
}