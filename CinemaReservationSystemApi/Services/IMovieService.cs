using CinemaReservation.Models;

namespace CinemaReservation.Services;

// Film yönetimi için gerekli operasyonların arayüzü
public interface IMovieService
{
    Task<IEnumerable<Movie>> GetAllMoviesAsync();
    Task<Movie?> GetMovieByIdAsync(int id);
    Task<IEnumerable<Movie>> SearchMoviesAsync(string title);
    Task<Movie> CreateMovieAsync(Movie movie);
    Task UpdateMovieAsync(Movie movie);
    Task DeleteMovieAsync(int id);
}