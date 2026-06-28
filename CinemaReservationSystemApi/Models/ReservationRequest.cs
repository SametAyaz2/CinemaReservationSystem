namespace CinemaReservation.Models;

public class ReservationRequest
{
    public int SeatId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}