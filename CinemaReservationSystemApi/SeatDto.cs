namespace CinemaReservation.Models.Dtos;

public class SeatDto
{
    public int Id { get; set; }
    public string RowNumber { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public bool IsReserved { get; set; }
}