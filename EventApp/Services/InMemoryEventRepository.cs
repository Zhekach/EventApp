using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using EventApp.Models;

namespace EventApp.Services;

public class InMemoryEventRepository : IEventRepository
{
    private readonly ConcurrentDictionary<Guid, Event> _events = new();


    public bool TryGetById(Guid id, [NotNullWhen(true)] out Event? result)
    {
        return _events.TryGetValue(id, out result);
    }

    public bool TryAdd(Event model)
    {
        return _events.TryAdd(model.Id, model);
    }

    public bool TryUpdate(Event newModel,  Event oldModel)
    {
        if(newModel.Id != oldModel.Id)
            return false;
        return _events.TryUpdate(newModel.Id, newModel, oldModel);
    }

    public bool TryRemove(Guid id)
    {
        return _events.TryRemove(id, out _);
    }

    public IEnumerable<Event> GetAll()
    {
        return _events.Values;
    }
}