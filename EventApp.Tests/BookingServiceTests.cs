using EventApp.Services;
using EventApp.Models;

namespace EventApp.Tests;

public class BookingServiceTests
{
    private readonly IBookingService _bookingService;
    private readonly IBookingRepository _bookingRepository;
    private readonly IEventRepository _eventRepository;
    private readonly BookingRequest _bookingRequest;

    public BookingServiceTests()
    {
        _eventRepository = new InMemoryEventRepository();
        _bookingRepository = new InMemoryBookingRepository();
        _bookingService = new BookingService(_bookingRepository, _eventRepository);
        _bookingRequest = new BookingRequest { TotalSeats = 2 };
    }

    [Fact]
    public async Task CreateBookingAsync_WithEventId_ReturnsPendingBooking()
    {
        //Arrange
        Guid eventId = AddNewEvent();

        //Act
        var booking = await _bookingService.CreateBookingAsync(eventId, _bookingRequest.TotalSeats);

        //Assert
        Assert.NotNull(booking);
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Equal(eventId, booking.EventId);
    }

    [Fact]
    public async Task CreateSeveralBookingsAsync_WithEventId_ReturnsBookingsWithDifferentIds()
    {
        //Arrange
        Guid eventId = AddNewEvent();

        //Act
        var booking1 = await _bookingService.CreateBookingAsync(eventId, _bookingRequest.TotalSeats);
        var booking2 = await _bookingService.CreateBookingAsync(eventId, _bookingRequest.TotalSeats);
        var booking3 = await _bookingService.CreateBookingAsync(eventId, _bookingRequest.TotalSeats);

        //Assert
        Assert.Distinct([booking1.Id, booking2.Id, booking3.Id]);
    }

    [Fact]
    public async Task GetBookingByIdAsync_WithExistingBooking_ReturnsEqualBookingInfo()
    {
        //Arrange
        Guid id = AddNewEvent();
        var bookingInfo = await _bookingService.CreateBookingAsync(id, _bookingRequest.TotalSeats);

        //Act
        var responsedBooking = await _bookingService.GetBookingByIdAsync(bookingInfo.Id);
        Assert.NotNull(responsedBooking);
        var responsedBookingInfo = new BookingInfo(responsedBooking);

        //Assert
        Assert.Equal(bookingInfo, responsedBookingInfo);
    }

    [Fact]
    public async Task GetBookingAsync_AfterConfirm_ReturnsConfirmedBooking()
    {
        //Arrange
        Guid id = AddNewEvent();
        var bookingInfo = await _bookingService.CreateBookingAsync(id, _bookingRequest.TotalSeats);
        Assert.True(_bookingRepository.TryConfirm(bookingInfo.Id, out _));

        //Act
        var responsedBooking = await _bookingService.GetBookingByIdAsync(bookingInfo.Id);

        //Assert
        Assert.NotNull(responsedBooking);
        Assert.Equal(BookingStatus.Confirmed, responsedBooking.Status);
    }

    [Fact]
    public async Task GetBookingAsync_AfterRejected_ReturnsRejectedBooking()
    {
        //Arrange
        Guid id = AddNewEvent();
        var bookingInfo = await _bookingService.CreateBookingAsync(id, _bookingRequest.TotalSeats);
        Assert.True(_bookingRepository.TryReject(bookingInfo.Id, out _));

        //Act
        var responsedBooking = await _bookingService.GetBookingByIdAsync(bookingInfo.Id);

        //Assert
        Assert.NotNull(responsedBooking);
        Assert.Equal(BookingStatus.Rejected, responsedBooking.Status);
    }

    [Fact]
    public async Task CreateBookingAsync_WithNonexistentEvent_ThrowsArgumentException()
    {
        //Arrange
        Guid id = Guid.NewGuid();

        //Act-Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.CreateBookingAsync(id, _bookingRequest.TotalSeats));
    }

    [Fact]
    public async Task CreateBookingAsync_WithDeletedEvent_ThrowsArgumentException()
    {
        //Arrange
        Guid id = AddNewEvent();
        Assert.True(_eventRepository.TryRemove(id));

        //Act-Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.CreateBookingAsync(id, _bookingRequest.TotalSeats));
    }

    [Fact]
    public async Task GetBookingByIdAsync_WithNonexistentBookingId_ReturnsNull()
    {
        //Arrange
        Guid id = Guid.NewGuid();


        //Act
        var bookingInfo = await _bookingService.GetBookingByIdAsync(id);

        //Assert
        Assert.Null(bookingInfo);
    }

    private Guid AddNewEvent()
    {
        var newEvent = Event.Create(
            "Test Event",
            new DateTime(2000, 1, 1),
            new DateTime(2000, 1, 2),
            10
        );
        Assert.True(_eventRepository.TryAdd(newEvent));

        return newEvent.Id;
    }
}