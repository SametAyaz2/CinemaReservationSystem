namespace CinemaReservation.Models.Dtos;

/// <summary>
/// Dashboard için genel istatistikleri temsil eder.
/// </summary>
public class DashboardStatisticsDto
{
    /// <summary>
    /// Toplam film sayısı.
    /// </summary>
    public int TotalMovies { get; set; }

    /// <summary>
    /// Toplam seans sayısı.
    /// </summary>
    public int TotalSessions { get; set; }

    /// <summary>
    /// Toplam rezervasyon sayısı.
    /// </summary>
    public int TotalReservations { get; set; }

    /// <summary>
    /// Boş koltuk sayısı.
    /// </summary>
    public int FreeSeats { get; set; }

    /// <summary>
    /// Dolu koltuk sayısı.
    /// </summary>
    public int ReservedSeats { get; set; }
}