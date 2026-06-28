using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.Models;

// Bir seansa ait koltuk bilgisini temsil eden varlık sınıfı
public class Seat
{
    public int Id { get; set; }
    
    // Koltuğun hangi seansa ait olduğu bilgisi
    public int SessionId { get; set; }
    public Session? Session { get; set; } // Navigasyon özelliği

    [Required]
    public string RowNumber { get; set; } = string.Empty;
    
    [Required]
    public string SeatNumber { get; set; } = string.Empty;

    // Koltuğun doluluk durumu
    public bool IsReserved { get; set; }

    // İlişki: Bir koltuğun en fazla bir rezervasyonu olabilir (1:1)
    public Reservation? Reservation { get; set; }
}
