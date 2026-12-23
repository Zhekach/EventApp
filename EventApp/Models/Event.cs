using System.Diagnostics.CodeAnalysis;
using EventApp.Models.Exceptions;

namespace EventApp.Models;

public record Event
{
    public Guid Id { get; }
    public string Title { get; private init; }
    public DateTime StartAt { get; private init; }
    public DateTime EndAt { get; private init; }
    public int TotalSeats { get; private init; }
    public int AvailableSeats { get; private init; }
    public string Description { get; private init; }

    private Event(string title, DateTime startAt, DateTime endAt, int totalSeats, string description)
    {
        Id = Guid.NewGuid();
        Title = title;
        StartAt = startAt;
        EndAt = endAt;
        TotalSeats = totalSeats;
        AvailableSeats = totalSeats;
        Description = description;
    }

    /// <summary>Creates an event after validating its title and dates.</summary>
    /// <exception cref="EventValidationException">The title is blank or the event does not end after it starts.</exception>
    public static Event Create(string title, DateTime startAt, DateTime endAt, int totalSeats, string description = "")
    {
        ValidateTitle(title);
        ValidateDateTime(startAt, endAt);
        ValidateTotalSeats(totalSeats);
        Event result = new Event(title, startAt, endAt, totalSeats, description);

        return result;
    }

    public Event Update(Event newEvent)
    {
        int reservedSeats = TotalSeats - AvailableSeats;

        if (newEvent.TotalSeats < reservedSeats)
            throw new EventValidationException("Количество мест в обновлённом мероприятии не может быть меньше " +
                                               "количества уже забронированных мест", nameof(newEvent.TotalSeats));

        return this with
        {
            Title = newEvent.Title,
            StartAt = newEvent.StartAt,
            EndAt = newEvent.EndAt,
            TotalSeats = newEvent.TotalSeats,
            AvailableSeats = newEvent.TotalSeats - reservedSeats,
            Description = newEvent.Description,
        };
    }

    public bool TryReserveSeats(int count, [NotNullWhen(true)] out Event? updated)
    {
        updated = null;

        if (count <= 0)
            throw new EventValidationException("Количество мест для бронирования должно быть положительным числом",
                nameof(count));

        if (count > AvailableSeats)
            return false;

        updated = this with
        {
            AvailableSeats = AvailableSeats - count
        };
        return true;
    }

    public bool TryReleaseSeats(int count, [NotNullWhen(true)] out Event? updated)
    {
        updated = null;

        if (count <= 0)
            throw new EventValidationException(
                "Количество мест для освобождения бронирования должно быть положительным числом", nameof(count));

        if (count > TotalSeats - AvailableSeats)
            return false;

        updated = this with
        {
            AvailableSeats = AvailableSeats + count
        };
        return true;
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

    private static void ValidateTotalSeats(int totalSeats)
    {
        if (totalSeats <= 0)
            throw new EventValidationException("Общее количество мест должно быть положительным", nameof(totalSeats));
    }
}