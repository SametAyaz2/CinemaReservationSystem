using System.ComponentModel.DataAnnotations;

namespace CinemaReservation.Models;

// Film bilgilerini temsil eden varlık sınıfı
public class Movie
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public int DurationMinutes { get; set; }

    // İlişki: Bir film birden fazla seansa sahip olabilir
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
    