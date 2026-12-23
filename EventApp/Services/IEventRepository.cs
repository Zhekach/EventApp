using System.Diagnostics.CodeAnalysis;
using EventApp.Models;

namespace EventApp.Services;

public interface IEventRepository
{
    public bool TryGetById(Guid id, [NotNullWhen(true)] out Event? result);
    public bool TryAdd(Event model);
    public bool TryUpdate(Event newModel,  Event oldModel);
    public bool TryRemove(Guid id);
    public IEnumerable<Event> GetAll();
}