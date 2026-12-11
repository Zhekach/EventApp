using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using EventApp.Models;
using EventApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventApp.Controllers;

[ApiController]
[Route("[controller]")]
public class EventsController(IEventService eventService, IBookingService bookingService) : ControllerBase
{
    /// <summary>
    /// Возвращает отфильтрованные и пагинированые события
    /// </summary>
    /// <param name="title"> - часть названия события; поиск без учёта регистра.</param>
    /// <param name="from"> - минимальная дата и время начала события, включительно.</param>
    /// <param name="to"> - максимальная дата и время окончания события, включительно.</param>
    /// <param name="page"> - номер страницы для пагинации результатов (по умолчанию = 1).</param>
    /// <param name="pageSize"> - количество элементов на странице от 1 до 100 (по умолчанию = 10).</param>
    /// <response code="200">Результат фильтрации и пагинации всех событий.</response>
    /// <response code="400">Некорректные параметры запроса.</response>
    [ProducesResponseType(typeof(PaginatedResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [HttpGet]
    public ActionResult<PaginatedResult> GetAll
    (
        [FromQuery] string? title,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10
    )
    {
        var eventsQuery = new EventsQuery(title, from, to, page, pageSize);
        
        return Ok(eventService.GetAll(eventsQuery));
    }

    /// <summary>
    /// Возвращает конкретное событие по его id, если такое событие существует
    /// </summary>
    /// <param name="id">Id для поиска события в формате Guid</param>
    /// <response code="200">Возвращает событие с требуемым id</response>
    /// <response code="400">Некорректный формат id</response>
    /// <response code="404">Событие с таким id не найдено</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public ActionResult<EventResponse> GetById([FromRoute] Guid id)
    {
        if (eventService.TryGetById(id, out var result) == false)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Создаёт бронирование для выбранного события
    /// </summary>
    /// <param name="id">Id для поиска события в формате Guid</param>
    /// <response code="202">Данные приняты в обработку.</response>
    /// <response code="404">Событие с таким id не найдено</response>
    [HttpPost("/events/{id}/book")]
    [ProducesResponseType(typeof(BookingInfo), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<BookingInfo>> CreateBooking([FromRoute] Guid id)
    {
        if(eventService.TryGetById(id, out var _) == false)
            return NotFound();
        
        var booking = await bookingService.CreateBookingAsync(id);
        var response = new BookingInfo(
            booking.Id,
            booking.EventId,
            booking.Status,
            booking.CreatedAt,
            booking.ProcessedAt);

        return AcceptedAtAction(nameof(GetBookingById), new { id = booking.Id }, response);
    }
    
    /// <summary>
    /// Возвращает информацию по бронированию по id бронирования, если такое бронирование существует
    /// </summary>
    /// <param name="id">Id для поиска бронирования в формате Guid</param>
    /// <response code="200">Возвращает бронирование с требуемым id</response>
    /// <response code="400">Некорректный формат id</response>
    /// <response code="404">бронирование с таким id не найдено</response>
    [HttpGet("/bookings/{id}")]
    [ProducesResponseType(typeof(BookingInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<BookingInfo>> GetBookingById([FromRoute] Guid id)
    {
        var booking = await bookingService.GetBookingAsync(id);
        if ( booking == null)
            return NotFound();

        var response = new BookingInfo(
            booking.Id,
            booking.EventId,
            booking.Status,
            booking.CreatedAt,
            booking.ProcessedAt);
        
        return Ok(response);
    }
    
    /// <summary>
    /// Создаёт новое событие по переданным данным
    /// </summary>
    /// <param name="newEvent">Модель данных события</param>
    /// <response code="201">Созданное событие и его адрес в заголовке Location.</response>
    /// <response code="400">Некорректные данные</response>
    [HttpPost]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    public ActionResult<EventResponse> Create([FromBody] EventRequest newEvent)
    {
        if (!eventService.TryAdd(newEvent, out var created))
            return BadRequest();

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет событие с переданным id по переданным данным, если такое событие есть в базе
    /// </summary>
    /// <param name="id">Id события</param>
    /// <param name="updateEvent">Модель данных для обновления события</param>
    /// <response code="200">Событие обновлено</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="404">События с таким id не найдено</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType, MediaTypeNames.Application.ProblemJson)]
    public IActionResult Update([FromRoute] Guid id, [FromBody] EventRequest updateEvent)
    {
        if (eventService.TryUpdate(id, updateEvent))
            return Ok();

        return NotFound();
    }

    /// <summary>
    /// Удаляет событие с переданным id по переданным данным, если такое событие есть в базе
    /// </summary>
    /// <param name="id">Id события</param>
    /// <response code="200">Событие удалено</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="404">События с таким id не найдено</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public IActionResult Delete([FromRoute] Guid id)
    {
        if (eventService.TryDelete(id))
            return Ok();

        return NotFound();
    }
}