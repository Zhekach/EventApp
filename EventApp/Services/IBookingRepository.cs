using EventApp.Models;

namespace EventApp.Services;

public interface IBookingRepository
{
    public bool TryAdd(Booking booking);
    public bool TryGet(Guid id, out Booking? booking);
    public bool TryDequeue(out Booking? booking);
    public bool TryConfirm(Guid id, out Booking? confirmedBooking);
    public bool TryReject(Guid id, out Booking? rejectedBooking);
}