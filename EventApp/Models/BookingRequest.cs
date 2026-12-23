using System.ComponentModel.DataAnnotations;

namespace EventApp.Models;

public record BookingRequest
{
    [Required(ErrorMessage = "Количество мест на мероприятии обязательно для заполнения")]
    [Range(1, 1_000_000,
        ErrorMessage = "Количество мест на мероприятии должно быть от 1 до 1 000 000")]
    public int TotalSeats { get; set; }
}