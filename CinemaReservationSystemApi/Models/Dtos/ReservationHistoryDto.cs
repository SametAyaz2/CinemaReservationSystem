namespace CinemaReservation.Models.Dtos;

/// <summary>
/// Kullanıcı rezervasyon geçmişini listelemek için kullanılan DTO.
/// </summary>
public class ReservationHistoryDto
{
    public int Id { get; set; }
    public int SeatId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string RowNumber { get; set; } = string.Empty;
    public int SessionId { get; set; }
    public DateTime ReservationTime { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}