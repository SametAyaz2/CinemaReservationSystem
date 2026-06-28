namespace CinemaReservation.Models.Dtos;

/// <summary>
/// Film detayında döndürülecek seans bilgilerini temsil eder.
/// </summary>
public class MovieSessionDto
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public string HallName { get; set; } = string.Empty;
    public int AvailableSeats { get; set; }
    public int ReservedSeats { get; set; }
}