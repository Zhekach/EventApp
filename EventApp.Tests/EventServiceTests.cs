using EventApp.Models;
using EventApp.Services;

namespace EventApp.Tests;

public class EventServiceTests
{
    private readonly IEventService _eventService;
    private readonly Random _random;
    private const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private readonly EventsQuery _eventsQueryDefault;

    public EventServiceTests()
    {
        _eventService = new EventService(new InMemoryEventRepository());
        _random = new Random();
        _eventsQueryDefault = new EventsQuery(null, null, null, 1, 10);
    }

    [Fact]
    public void TryAdd_WithValidData_CreatesEvent()
    {
        //Arrange
        var newEventTitle = "Test Title";
        var newEventDescription = "Test Description";
        var newEventStartDate = new DateTime(2000, 1, 1);
        var newEventEndDate = new DateTime(2000, 1, 2);
        var newEventTotalSeats = 5;
        var newEvent = new EventRequest
        {
            Title = newEventTitle,
            Description = newEventDescription,
            StartAt = newEventStartDate,
            EndAt = newEventEndDate,
            TotalSeats = newEventTotalSeats,
        };

        //Act
        var isEventAdded = _eventService.TryAdd(newEvent, out var addedEvent);

        //Assert
        Assert.True(isEventAdded);
        Assert.NotNull(addedEvent);
        Assert.NotEqual(Guid.Empty, addedEvent.Id);
        Assert.Equal(addedEvent, Assert.Single(_eventService.GetAll(_eventsQueryDefault).CurrentEvents));
        Assert.Equal(newEventTitle, addedEvent.Title);
        Assert.Equal(newEventDescription, addedEvent.Description);
        Assert.Equal(newEventStartDate, addedEvent.StartAt);
        Assert.Equal(newEventEndDate, addedEvent.EndAt);
        Assert.Equal(newEventTotalSeats, addedEvent.TotalSeats);
    }

    [Fact]
    public void TryAdd_WithEmptyTitle_ReturnsFalse()
    {
        // Arrange
        var request = GenerateNewEventRequest(string.Empty);

        // Act
        var added = _eventService.TryAdd(request, out var created);

        // Assert
        Assert.False(added);
        Assert.Null(created);
        Assert.Empty(_eventService.GetAll(_eventsQueryDefault).CurrentEvents);
    }

    [Fact]
    public void TryAdd_WithEndBeforeStart_ReturnsFalse()
    {
        // Arrange
        var startAt = new DateTime(2000, 1, 2);
        var request = GenerateNewEventRequest("Conference", startAt, startAt.AddDays(-1), 5);

        // Act
        var added = _eventService.TryAdd(request, out var created);

        // Assert
        Assert.False(added);
        Assert.Null(created);
        Assert.Empty(_eventService.GetAll(_eventsQueryDefault).CurrentEvents);
    }

    [Fact]
    public void GetAll_WithExistingEvents_ReturnsAllEvents()
    {
        //Arrange
        var newEventTitle1 = "Title1";
        var newEventTitle2 = "Title2";
        var newEventTitle3 = "Title3";

        var newEvent1 = GenerateNewEventRequest(newEventTitle1);
        var newEvent2 = GenerateNewEventRequest(newEventTitle2);
        var newEvent3 = GenerateNewEventRequest(newEventTitle3);
        var eventsQueryPage = 1;
        var eventsQueryPageSize = 3;
        var eventsQuery = new EventsQuery(null, null, null, eventsQueryPage, eventsQueryPageSize);

        //Act
        var isEventsAdded = _eventService.TryAdd(newEvent1, out _);
        isEventsAdded &= _eventService.TryAdd(newEvent2, out _);
        isEventsAdded &= _eventService.TryAdd(newEvent3, out _);
        var paginatedEvents = _eventService.GetAll(eventsQuery);

        //Assert
        Assert.True(isEventsAdded);
        Assert.Equal(3, paginatedEvents.TotalEventsCount);
        Assert.Equal(3, paginatedEvents.CurrentEvents.Count);
        Assert.Equal(3, paginatedEvents.CurrentPageEventsCount);
        Assert.Equal(eventsQueryPage, paginatedEvents.CurrentPageNumber);
        Assert.Contains(paginatedEvents.CurrentEvents, e => e.Title == newEventTitle1);
        Assert.Contains(paginatedEvents.CurrentEvents, e => e.Title == newEventTitle2);
        Assert.Contains(paginatedEvents.CurrentEvents, e => e.Title == newEventTitle3);
    }

    [Fact]
    public void GetById_WithExistingId_ReturnsEvent()
    {
        //Arrange
        var newEventTitle1 = "Title1";
        var newEventTitle2 = "Title2";
        var request1 = GenerateNewEventRequest(newEventTitle1);
        var request2 = GenerateNewEventRequest(newEventTitle2);

        //Act
        var iseventsAdded = _eventService.TryAdd(request1, out _);
        iseventsAdded &= _eventService.TryAdd(request2, out _);
        var paginatedEvents = _eventService.GetAll(_eventsQueryDefault);
        var eventsResponse = paginatedEvents.CurrentEvents;

        //Assert
        Assert.True(iseventsAdded);

        foreach (var expected in new[] { request1, request2 })
        {
            var expectedId = Assert.Single(eventsResponse, e => e.Title == expected.Title).Id;
            var isEventFound = _eventService.TryGetById(expectedId, out var actualResponse);

            Assert.True(isEventFound);
            Assert.NotNull(actualResponse);
            Assert.Equal(expectedId, actualResponse.Id);
            Assert.Equal(expected.Title, actualResponse.Title);
            Assert.Equal(expected.StartAt, actualResponse.StartAt);
            Assert.Equal(expected.EndAt, actualResponse.EndAt);
        }
    }

    [Fact]
    public void TryUpdate_WithExistingId_UpdatesEvent()
    {
        //Arrange
        var baseTitle = "Base title";
        var baseRequest = GenerateNewEventRequest(baseTitle);
        var updateEventRequest = baseRequest with
        {
            Title = "Update Title",
            Description = "Updated description",
            StartAt = baseRequest.StartAt.AddDays(3),
            EndAt = baseRequest.EndAt.AddDays(3),
        };

        Assert.True(_eventService.TryAdd(baseRequest, out var baseEventResponse));
        Assert.NotNull(baseEventResponse);
        var eventId = baseEventResponse.Id;

        //Act
        var isUpdated = _eventService.TryUpdate(eventId, updateEventRequest);
        var isUpdateReceivedById = _eventService.TryGetById(eventId, out var updatedEventResponse);

        //Assert
        Assert.True(isUpdated);
        Assert.True(isUpdateReceivedById);
        Assert.NotNull(updatedEventResponse);
        Assert.Equal(eventId, updatedEventResponse.Id);
        Assert.Equal(updateEventRequest.Title, updatedEventResponse.Title);
        Assert.Equal(updateEventRequest.Description, updatedEventResponse.Description);
        Assert.Equal(updateEventRequest.StartAt, updatedEventResponse.StartAt);
        Assert.Equal(updateEventRequest.EndAt, updatedEventResponse.EndAt);
    }

    [Fact]
    public void TryDelete_WithExistingId_DeletesEvent()
    {
        //Arrange
        var titleToDelete = "Title to delete";
        var titleToKeep = "Title to keep";
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(titleToDelete), out var eventToDelete));
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(titleToKeep), out var eventToKeep));
        Assert.NotNull(eventToDelete);
        Assert.NotNull(eventToKeep);
        var eventToDeleteId = eventToDelete.Id;
        var eventToKeepId = eventToKeep.Id;

        //Act
        var isDeleted = _eventService.TryDelete(eventToDeleteId);

        //Assert
        Assert.True(isDeleted);
        Assert.False(_eventService.TryGetById(eventToDeleteId, out var deletedEventResponse));
        Assert.Null(deletedEventResponse);

        var eventToKeepResponse = Assert.Single(_eventService.GetAll(_eventsQueryDefault).CurrentEvents);
        Assert.Equal(eventToKeepId, eventToKeepResponse.Id);
    }

    [Fact]
    public void FilterByTitle_WithDifferentTitles_GetEventsWithCorrectTitles()
    {
        //Arrange
        var filterOkTitles = new[]
        {
            "Filter",
            "c324_FiLtEr654",
            "filtersdfsdfsdf",
        };
        var filterNotOkTitles = new[]
        {
            "Filt3r",
            "filtefsdfsdf",
            "ffilte"
        };
        var filterKey = "filter";

        foreach (var title in filterOkTitles)
        {
            Assert.True(_eventService.TryAdd(GenerateNewEventRequest(title), out _));
        }

        foreach (var title in filterNotOkTitles)
        {
            Assert.True(_eventService.TryAdd(GenerateNewEventRequest(title), out _));
        }

        var filterQuery = new EventsQuery(filterKey, null, null, 1, 10);


        //Act
        var events = _eventService.GetAll(filterQuery).CurrentEvents;

        //Assert
        var eventsResponseTitles = events
            .Select(e => e.Title)
            .Order()
            .ToArray();
        var sortedEventsOkTitles = filterOkTitles
            .Distinct()
            .Order()
            .ToArray();
        
        Assert.Equal(sortedEventsOkTitles, eventsResponseTitles);
    }

    [Fact]
    public void FilterByDate_WithDifferentDates_GetEventsWithCorrectDates()
    {
        //Arrange
        var filterDateStartAt = new DateTime(1900, 1, 1);
        var filterDateEndAt = new DateTime(1999, 12, 31);

        var eventTitleWithCorrectDate = "Date is correct";
        var eventTitleWithNotCorrectDate = "Date is not correct";
        var correctEventsCount = 3;

        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(eventTitleWithCorrectDate,
            new DateTime(1900, 1, 1), new DateTime(1999, 12, 31), 5), out _));
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(eventTitleWithCorrectDate,
            new DateTime(1900, 1, 1), new DateTime(1900, 12, 31), 5), out _));
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(eventTitleWithCorrectDate,
            new DateTime(1999, 12, 30), new DateTime(1999, 12, 31), 5), out _));
       
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(eventTitleWithNotCorrectDate,
            new DateTime(1899, 12, 31), new DateTime(1999, 12, 31), 5), out _));
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(eventTitleWithNotCorrectDate,
            new DateTime(1999, 12, 31), new DateTime(2000, 12, 31), 5), out _));
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(eventTitleWithNotCorrectDate,
            new DateTime(1900, 1, 1), new DateTime(2000, 1, 1), 5), out _));
        
        var filterQuery = new EventsQuery(null, filterDateStartAt, filterDateEndAt, 1, 10);

        //Act
        var events = _eventService.GetAll(filterQuery).CurrentEvents;

        //Assert
        foreach (var eventResponse in events)
        {
            Assert.Equal(eventTitleWithCorrectDate, eventResponse.Title);
        }
        Assert.DoesNotContain(events, e => e.Title == eventTitleWithNotCorrectDate);
        Assert.True(events.Count() == correctEventsCount);
    }

    [Fact]
    public void EventsPagination_WithManyEvents_GetPaginateEvents()
    {
        //Arrange
        var totalEventsCount = 156;
        var startAtDate = new DateTime(1900, 1, 1);
        var endAtDate = new DateTime(1901, 1, 1);
        for (int i = 1; i <= totalEventsCount; i++)
        {
            Assert.True(_eventService.TryAdd(GenerateNewEventRequest("Title" + i, startAtDate, endAtDate, 5), out _));
            startAtDate = startAtDate.AddDays(1);
        }
        var filterQuery = new EventsQuery(null, null, null, 16, 10);
        
        //Act
        var paginatedEvents = _eventService.GetAll(filterQuery);
        
        //Assert
        Assert.Equal(totalEventsCount, paginatedEvents.TotalEventsCount);
        foreach (var eventResponse in paginatedEvents.CurrentEvents)
        {
            Assert.Contains("15", eventResponse.Title);
        }
        Assert.Equal(16, paginatedEvents.CurrentPageNumber);
        Assert.Equal(6, paginatedEvents.CurrentPageEventsCount);
    }

    [Fact]
    public void FilterByCombinedConditions_WithManyEvents_GetFilteredEvents()
    {
        //Arrange
        var titleFilterKey = "TitleFilter";
        var filterDateStartAt = new DateTime(1900, 1, 1);
        var filterDateEndAt = new DateTime(1999, 12, 31);
        var filterQuery = new EventsQuery(titleFilterKey, filterDateStartAt, filterDateEndAt, 1, 10);
        
        var correctEventsCount = 2;
        //CorrectEvents
        Assert.True(_eventService.TryAdd(new EventRequest
        {
            Title = titleFilterKey + "qwerty",
            StartAt = new DateTime(1900, 1, 1),
            EndAt = new DateTime(1999, 1, 1),
            TotalSeats = 5
        }, out _));
        Assert.True(_eventService.TryAdd(new EventRequest
        {
            Title = titleFilterKey.ToUpper(),
            StartAt = new DateTime(1958, 1, 1),
            EndAt = new DateTime(1958, 1, 2),
            TotalSeats = 5
        }, out _));
        
        //NotCorrectEvents
        Assert.True(_eventService.TryAdd(new EventRequest
        {
            Title = "Title1Filter",
            StartAt = new DateTime(1900, 1, 1),
            EndAt = new DateTime(1999, 1, 1),
            TotalSeats = 5
        }, out _));
        Assert.True(_eventService.TryAdd(new EventRequest
        {
            Title = titleFilterKey + "qwerty",
            StartAt = new DateTime(1800, 1, 1),
            EndAt = new DateTime(1999, 1, 1),
            TotalSeats = 5
        }, out _));
        Assert.True(_eventService.TryAdd(new EventRequest
        {
            Title = titleFilterKey + "qwerty",
            StartAt = new DateTime(1900, 1, 1),
            EndAt = new DateTime(2999, 1, 1),
            TotalSeats = 5
        }, out _));
        Assert.True(_eventService.TryAdd(new EventRequest
        {
            Title = "TitleFilt3r" + "qwerty",
            StartAt = new DateTime(900, 1, 1),
            EndAt = new DateTime(1999, 1, 1),
            TotalSeats = 5
        }, out _));
        Assert.True(_eventService.TryAdd(new EventRequest
        {
            Title = "Title1Filter" + "qwerty",
            StartAt = new DateTime(1900, 1, 1),
            EndAt = new DateTime(2999, 1, 1),
            TotalSeats = 5
        }, out _));
        
        //Act
        var events = _eventService.GetAll(filterQuery).CurrentEvents;
        
        //Assert
        foreach (var eventResponse in events)
        {
            Assert.True(eventResponse.Title.Contains(titleFilterKey, StringComparison.InvariantCultureIgnoreCase));
            Assert.True(filterDateStartAt <= eventResponse.StartAt);
            Assert.True(filterDateEndAt >= eventResponse.EndAt);
        }
        
        Assert.Equal(correctEventsCount, events.Count);
        
    }

    [Fact]
    public void TryGetById_WithNotExistingId_ReturnsFalse()
    {
        //Arrange 
        var wrongId = Guid.NewGuid();
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(), out _));
        
        //Act
        var isEventReceived = _eventService.TryGetById(wrongId, out var eventResponse);
        
        //Assert
        Assert.False(isEventReceived);
        Assert.Null(eventResponse);
    }
    
    [Fact]
    public void TryUpdateById_WithNotExistingId_ReturnsFalse()
    {
        //Arrange 
        var wrongId = Guid.NewGuid();
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(), out _));
        var newModelToUpdate = GenerateNewEventRequest();
        
        //Act
        var eventUntilUpdate = _eventService.GetAll(_eventsQueryDefault).CurrentEvents.Single();
        Assert.False(_eventService.TryUpdate(wrongId, newModelToUpdate));
        var eventAfterUpdate = _eventService.GetAll(_eventsQueryDefault).CurrentEvents.Single();
        
        //Assert
        Assert.Equal(eventUntilUpdate, eventAfterUpdate);
    }

    [Fact]
    public void TryUpdateById_WithNotCorrectDates_ReturnsFalse()
    {
        //Arrange
        var newDateStartAt = new DateTime(1900, 1, 1);
        var newDateEndAt = new DateTime(999, 1, 1);
        var newModelToUpdate = GenerateNewEventRequest("Title", newDateStartAt, newDateEndAt, 5);
        Assert.True(_eventService.TryAdd(GenerateNewEventRequest(), out var eventUntilUpdate));
        Assert.NotNull(eventUntilUpdate);
        var eventId = eventUntilUpdate.Id;

        //Act
        Assert.False(_eventService.TryUpdate(eventId, newModelToUpdate));
        var eventAfterUpdate = _eventService.GetAll(_eventsQueryDefault).CurrentEvents.Single();
        
        //Assert
        Assert.Equal(eventUntilUpdate, eventAfterUpdate);
    }

    private EventRequest GenerateNewEventRequest(string title, string description = "description")
    {
        var startAt = new DateTime(2000, 1, 1);
        var endAt = new DateTime(2000, 1, 2);
        var totalSeats = 5;
        return new EventRequest
        {
            Title = title,
            StartAt = startAt,
            EndAt = endAt,
            Description = description,
            TotalSeats = totalSeats
        };
    }

    private EventRequest GenerateNewEventRequest(string title, DateTime startAt, DateTime endAt, int  totalSeats, 
        string description = "description")
    {
        return new EventRequest
        {
            Title = title,
            StartAt = startAt,
            EndAt = endAt,
            Description = description,
            TotalSeats = totalSeats
        };
    }

    private EventRequest GenerateNewEventRequest()
    {
        var randomTitle = _random.GetString(chars, 5);

        return GenerateNewEventRequest(randomTitle);
    }
}