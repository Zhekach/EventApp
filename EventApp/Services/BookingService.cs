using EventApp.Models;
using EventApp.Models.Exceptions;

namespace EventApp.Services;

public class BookingService(IBookingRepository bookingRepository, IEventRepository eventRepository) : IBookingService
{
    private readonly object _bookingLock = new();

    public Task<BookingInfo> CreateBookingAsync(Guid eventId, int count)
    {
        lock (_bookingLock)
        {
            if (eventRepository.TryGetById(eventId, out var currentEvent) == false)
                throw new ArgumentException($"Event with id {eventId} not found");

            if (currentEvent.TryReserveSeats(count, out var updatedEvent) == false)
                throw new NoAvailableSeatsException($"Не удалось забронировать места в количестве {count} шт. " +
                                                    $"Доступны места в количестве {currentEvent.AvailableSeats} шт.");

            var booking = Booking.Create(eventId, count);

            if (eventRepository.TryUpdate(updatedEvent, currentEvent) == false)
                throw new InvalidOperationException("Не удалось обновить событие после бронирования мест");

            if (bookingRepository.TryAdd(booking) == false)
            {
                if (eventRepository.TryUpdate(currentEvent, updatedEvent) == false)
                    throw new InvalidOperationException("Не удалось восстановить событие после отмены бронирования мест");
                
                throw new InvalidOperationException("Не удалось сохранить бронирование");
            }

            return Task.FromResult(new BookingInfo(booking));
        }
    }

    public Task<Booking?> GetBookingByIdAsync(Guid bookingId)
    {
        bookingRepository.TryGet(bookingId, out var booking);

        return Task.FromResult(booking);
    }
}