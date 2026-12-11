using EventApp.Models;

namespace EventApp.Services;

public class BookingService(IBookingRepository repository, IEventService eventService) : IBookingService
{
    private readonly IBookingRepository _repository = repository;
    private readonly IEventService _eventService = eventService;

    public Task<BookingInfo> CreateBookingAsync(Guid eventId)
    {
        if (_eventService.TryGetById(eventId, out _) == false)
            throw new ArgumentException($"Event with id {eventId} not found");
        
        var newBooking = Booking.Create(eventId);
        if (_repository.TryAdd(newBooking) == false)
            throw new InvalidOperationException("не удалось сохранить бронирование");
        
        return Task.FromResult(new BookingInfo(newBooking));
    }

    public Task<Booking?> GetBookingByIdAsync(Guid bookingId)
    {
        _repository.TryGet(bookingId, out var booking);
        
        return Task.FromResult(booking);
    }
}