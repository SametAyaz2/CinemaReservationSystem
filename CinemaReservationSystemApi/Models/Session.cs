using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.Models;

// Film seanslarını temsil eden varlık sınıfı
public class Session
{
    public int Id { get; set; }
    
    // Seansın bağlı olduğu film kimliği
    public int MovieId { get; set; }
    public Movie? Movie { get; set; } // Navigasyon özelliği: Seans bir filme aittir

    [Required]
    public DateTime StartTime { get; set; }
    
    [Required]
    public string HallName { get; set; } = string.Empty;

    // İlişki: Bir seansın birçok koltuğu bulunur
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
}
