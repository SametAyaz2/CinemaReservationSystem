using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.Models;

// Rezervasyon kayıtlarını temsil eden varlık sınıfı
public class Reservation
{
    public int Id { get; set; }

    // Rezervasyonun yapıldığı koltuk kimliği
    public int SeatId { get; set; }
    public Seat? Seat { get; set; } // Navigasyon özelliği

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    public string CustomerEmail { get; set; } = string.Empty;

    // Rezervasyonun oluşturulma zamanı
    public DateTime ReservationTime { get; set; } = DateTime.Now;
}