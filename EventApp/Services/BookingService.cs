using EventApp.Models;

namespace EventApp.Services;

public class BookingService(IBookingRepository repository, IEventService eventService) : IBookingService
{
    private readonly IBookingRepository _repository = repository;
    private readonly IEventService _eventService = eventService;
    private readonly object _bookingLock = new();

    public Task<BookingInfo> CreateBookingAsync(Guid eventId)
    {
        lock (_bookingLock)
        {
            if (_eventService.TryGetById(eventId, out _) == false)
                throw new ArgumentException($"Event with id {eventId} not found");
            
            //if(_eventService.TryReserveSeats(eventId) == false)
            //    throw new InvalidOperationException("Не удалось забронировать места");
                
            
            var newBooking = Booking.Create(eventId);
            if (_repository.TryAdd(newBooking) == false)
                throw new InvalidOperationException("Не удалось сохранить бронирование");

            return Task.FromResult(new BookingInfo(newBooking));
        }
    }

    public Task<Booking?> GetBookingByIdAsync(Guid bookingId)
    {
        _repository.TryGet(bookingId, out var booking);

        return Task.FromResult(booking);
    }
}