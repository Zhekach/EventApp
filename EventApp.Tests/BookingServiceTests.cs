using EventApp.Services;
using EventApp.Models;

namespace EventApp.Tests;

public class BookingServiceTests
{
    private readonly IBookingService _bookingService;
    private readonly IBookingRepository _bookingRepository;

    public BookingServiceTests()
    {
        _bookingRepository = new InMemoryBookingRepository();
        _bookingService = new BookingService(_bookingRepository);
    }

    [Fact]
    public async Task CreateBookingAsync_WithEventId_ReturnsPendingBooking()
    {
        //Arrange
        Guid eventId = Guid.NewGuid();

        //Act
        var booking = await _bookingService.CreateBookingAsync(eventId);

        //Assert
        Assert.NotNull(booking);
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Equal(eventId, booking.EventId);
    }

    [Fact]
    public async Task CreateSeveralBookingsAsync_WithEventId_ReturnsBookingsWithDifferentIds()
    {
        //Arrange
        Guid eventId = Guid.NewGuid();

        //Act
        var booking1 = await _bookingService.CreateBookingAsync(eventId);
        var booking2 = await _bookingService.CreateBookingAsync(eventId);
        var booking3 = await _bookingService.CreateBookingAsync(eventId);

        //Assert
        Assert.Distinct([booking1.Id, booking2.Id, booking3.Id]);
    }

    [Fact]
    public async Task GetBookingByIdAsync_WithExistingBooking_ReturnsEqualBookingInfo()
    {
        //Arrange
        Guid id = Guid.NewGuid();
        var bookingInfo = await _bookingService.CreateBookingAsync(id);

        //Act
        var responsedBooking = await _bookingService.GetBookingAsync(bookingInfo.Id);
        Assert.NotNull(responsedBooking);
        var responsedBookingInfo = new BookingInfo(responsedBooking);

        //Assert
        Assert.Equal(bookingInfo, responsedBookingInfo);
    }

    [Fact]
    public async Task GetBookingAsync_AfterConfirm_ReturnsConfirmedBooking()
    {
        //Arrange
        Guid id = Guid.NewGuid();
        var bookingInfo = await _bookingService.CreateBookingAsync(id);
        Assert.True(_bookingRepository.TryConfirm(bookingInfo.Id, out _));

        //Act
        var responsedBooking = await _bookingService.GetBookingAsync(bookingInfo.Id);

        //Assert
        Assert.NotNull(responsedBooking);
        Assert.Equal(BookingStatus.Confirmed, responsedBooking.Status);
    }
    
    [Fact]
    public async Task GetBookingAsync_AfterRejected_ReturnsRejectedBooking()
    {
        //Arrange
        Guid id = Guid.NewGuid();
        var bookingInfo = await _bookingService.CreateBookingAsync(id);
        Assert.True(_bookingRepository.TryReject(bookingInfo.Id, out _));

        //Act
        var responsedBooking = await _bookingService.GetBookingAsync(bookingInfo.Id);

        //Assert
        Assert.NotNull(responsedBooking);
        Assert.Equal(BookingStatus.Rejected, responsedBooking.Status);
    }
}