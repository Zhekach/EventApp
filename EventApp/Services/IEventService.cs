using System.Diagnostics.CodeAnalysis;
using EventApp.Models;

namespace EventApp.Services;

public interface IEventService
{
    public PaginatedResult GetAll(EventsQuery query);
    public bool TryGetById(Guid id, out EventResponse? result);

    /// <summary>Attempts to create and store an event.</summary>
    /// <param name="model">The event data.</param>
    /// <param name="created">The stored event on success.</param>
    /// <returns><c>true</c> if the event was stored, or <c>false</c> if validation failed or the ID already exists.</returns>
    public bool TryAdd(EventRequest model, [NotNullWhen(true)] out EventResponse? created);

    public bool TryUpdate(Guid id, EventRequest model);
    public bool TryDelete(Guid id);
}