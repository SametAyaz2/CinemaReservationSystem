namespace CinemaReservation.Models.Dtos;

/// <summary>
/// Seans listesini döndürmek için kullanılan basit temsil.
/// </summary>
public class SessionSummaryDto
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string HallName { get; set; } = string.Empty;
    public int AvailableSeats { get; set; }
    public int ReservedSeats { get; set; }
}