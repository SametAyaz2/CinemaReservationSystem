namespace CinemaReservation.Models.Dtos;

/// <summary>
/// Film detayını ve ilgili seans bilgilerini içerir.
/// </summary>
public class MovieDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public List<MovieSessionDto> Sessions { get; set; } = new();
}