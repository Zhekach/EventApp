namespace EventApp.Models;

public record Event 
{
    public Guid Id { get; }
    public string Title { get; private init; }
    public DateTime StartAt { get; private init; }
    public DateTime EndAt { get; private init; }
    public string Description { get; private init; }

    private Event(string title, DateTime startAt, DateTime endAt, string description)
    {
        Id = Guid.NewGuid();
        Title = title;
        StartAt = startAt;
        EndAt = endAt;
        Description = description;
    }

    /// <summary>Creates an event after validating its title and dates.</summary>
    /// <exception cref="EventValidationException">The title is blank or the event does not end after it starts.</exception>
    public static Event Create(string title, DateTime startAt,  DateTime endAt, string description = "")
    {
        ValidateTitle(title);
        ValidateDateTime(startAt, endAt);
        Event result = new Event(title, startAt, endAt, description);
        
        return result;
    }

    public Event Update(Event newEvent)
    {
        return this with
        {
            Title = newEvent.Title,
            Description = newEvent.Description,
            StartAt = newEvent.StartAt,
            EndAt = newEvent.EndAt
        };
    }
    
    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new EventValidationException("Название не может быть пустым", nameof(title));
    }

    private static void ValidateDateTime(DateTime startAt, DateTime endAt)
    {
        if (endAt <= startAt)
            throw new EventValidationException("Дата начала должна быть раньше даты окончания", nameof(endAt));
    }
}