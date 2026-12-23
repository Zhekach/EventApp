using EventApp.Controllers;
using EventApp.Models;
using EventApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventApp.Tests;

public class EventsControllerTests
{
    [Fact]
    public void Create_WithValidData_ReturnsCreatedEventAndGetByIdRoute()
    {
        var eventService = new EventService(new InMemoryEventRepository());
        var controller = new EventsController(
            eventService, 
            new BookingService( new InMemoryBookingRepository(), eventService));
        var request = new EventRequest
        {
            Title = "Title",
            StartAt = new DateTime(2000, 1, 1),
            EndAt = new DateTime(2000, 1, 2)
        };

        var result = controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var item = Assert.IsType<EventResponse>(created.Value);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Equal(nameof(EventsController.GetById), created.ActionName);
        Assert.NotNull(created.RouteValues);
        Assert.Equal(item.Id, Assert.IsType<Guid>(created.RouteValues["id"]));
        Assert.Equal(string.Empty, item.Description);
    }
}
