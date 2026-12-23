using System.Diagnostics.CodeAnalysis;
using EventApp.Models;

namespace EventApp.Services;

public class EventService(IEventRepository eventRepository) : IEventService
{
    public PaginatedResult GetAll(EventsQuery query)
    {
        var filteredEvents = GetFilteredEvents(query);

        return GetPaginatedResult(filteredEvents, query);
    }

    public bool TryGetById(Guid id, out EventResponse? result)
    {
        if (eventRepository.TryGetById(id, out Event? model) == false)
        {
            result = null;
            return false;
        }

        result = MapModelToResponse(model);
        return true;
    }

    public bool TryAdd(EventRequest modelRequest, [NotNullWhen(true)] out EventResponse? created)
    {
        created = null;
        Event model;
        try
        {
            model = MapRequestToModel(modelRequest);
        }
        catch (ArgumentException)
        {
            return false;
        }

        if (!eventRepository.TryAdd(model))
            return false;

        created = MapModelToResponse(model);
        return true;
    }

    public bool TryUpdate(Guid id, EventRequest modelRequest)
    {
        if (eventRepository.TryGetById(id, out var oldModel) == false)
            return false;

        try
        {
            var newModel = MapRequestToModel(modelRequest);
            var updatedModel = oldModel.Update(newModel);

            if (eventRepository.TryUpdate(updatedModel, oldModel) == false)
                return false;
        }
        catch (ArgumentException)
        {
            return false;
        }

        return true;
    }

    public bool TryDelete(Guid id)
    {
        return eventRepository.TryRemove(id);
    }

    private IEnumerable<Event> GetFilteredEvents(EventsQuery query)
    {
        IEnumerable<Event> filtered = eventRepository.GetAll();

        if (string.IsNullOrWhiteSpace(query.Title) == false)
        {
            filtered = filtered.Where(e => e.Title.Contains(query.Title, StringComparison.InvariantCultureIgnoreCase));
        }

        if (query.From is not null)
        {
            filtered = filtered.Where(e => e.StartAt >= query.From);
        }

        if (query.To is not null)
        {
            filtered = filtered.Where(e => e.EndAt <= query.To);
        }

        return filtered;
    }

    private PaginatedResult GetPaginatedResult(IEnumerable<Event> events, EventsQuery query)
    {
        var totalItemsCount = events.Count();
        long itemsSkipCount = ((long)query.Page - 1) * query.PageSize;

        if (itemsSkipCount >= totalItemsCount)
        {
            var emptyResult = new PaginatedResult(totalItemsCount, new List<EventResponse>(), query.Page, 0);

            return emptyResult;
        }

        var items = events
            .OrderBy(e => e.StartAt)
            .ThenBy(e => e.Title)
            .Skip((int)itemsSkipCount)
            .Take(query.PageSize);

        var resultItems = new List<EventResponse>();
        foreach (var item in items)
        {
            resultItems.Add(MapModelToResponse(item));
        }

        var result = new PaginatedResult(totalItemsCount, resultItems, query.Page, resultItems.Count);

        return result;
    }

    private Event MapRequestToModel(EventRequest modelRequest)
    {
        var model = Event.Create(
            modelRequest.Title,
            modelRequest.StartAt,
            modelRequest.EndAt,
            modelRequest.TotalSeats,
            modelRequest.Description ?? string.Empty);

        return model;
    }

    private EventResponse MapModelToResponse(Event model)
    {
        return new EventResponse(
            model.Id,
            model.Title,
            model.StartAt,
            model.EndAt,
            model.TotalSeats,
            model.AvailableSeats,
            model.Description);
    }
}