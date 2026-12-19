namespace EventApp.Services;

public class BookingBackgroundService : BackgroundService
{
    private readonly IBookingRepository _repository;
    private readonly ILogger<BookingBackgroundService> _logger;

    public BookingBackgroundService(IBookingRepository repository, ILogger<BookingBackgroundService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BookingBackgroundService is starting.");

        while (stoppingToken.IsCancellationRequested == false)
        {
            try
            {
                if (_repository.TryDequeue(out var booking) == false ||
                    booking == null)
                {
                    await Task.Delay(5000, stoppingToken);
                    continue;
                }

                _logger.LogInformation($"Booking with id {booking.Id} : start processing");
                await Task.Delay(10000, stoppingToken);

                _logger.LogInformation(_repository.TryConfirm(booking.Id, out _)
                    ? $"Booking with id {booking.Id} : confirmed"
                    : $"Booking with id {booking.Id} : not confirmed");

                _logger.LogInformation($"Booking with id {booking.Id} : end processing");
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("BookingBackgroundService gracefully stopped.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
            }
        }

        _logger.LogInformation("Booking background service stopped");
    }
}