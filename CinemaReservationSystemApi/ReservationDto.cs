namespace CinemaReservation.Models.Dtos;

public class ReservationDto
{
    public int Id { get; set; }
    public int SeatId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTime ReservationTime { get; set; }
}