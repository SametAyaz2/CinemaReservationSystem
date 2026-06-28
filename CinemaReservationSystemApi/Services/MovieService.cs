using CinemaReservation.Data;
using CinemaReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaReservation.Services;

// Film verilerini yöneten servis sınıfı
public class MovieService : IMovieService
{
    private readonly AppDbContext _context;

    public MovieService(AppDbContext context)
    {
        _context = context;
    }

    // Tüm filmleri seanslarıyla birlikte getirir
    public async Task<IEnumerable<Movie>> GetAllMoviesAsync() => 
        await _context.Movies.Include(m => m.Sessions).ToListAsync();

    // Belirli bir filmi seanslarıyla birlikte id üzerinden getirir
    public async Task<Movie?> GetMovieByIdAsync(int id) => 
        await _context.Movies
            .Include(m => m.Sessions)
                .ThenInclude(s => s.Seats)
            .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<IEnumerable<Movie>> SearchMoviesAsync(string title) =>
        await _context.Movies
            .Where(m => m.Title.Contains(title))
            .Include(m => m.Sessions)
            .ToListAsync();

    // Yeni film ekler
    public async Task<Movie> CreateMovieAsync(Movie movie)
    {
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return movie;
    }

    // Mevcut film bilgilerini günceller
    public async Task UpdateMovieAsync(Movie movie)
    {
        _context.Entry(movie).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    // Belirtilen filme ait kaydı siler
    public async Task DeleteMovieAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }
    }
}