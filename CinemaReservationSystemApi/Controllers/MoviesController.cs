using CinemaReservation.Models;
using CinemaReservation.Models.Dtos;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaReservation.Controllers;


/// <summary>
/// Film yönetimi ve arama endpointlerini sağlar.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    /// <summary>
    /// Tüm filmleri listeler.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
    {
        var movies = await _movieService.GetAllMoviesAsync();
        var movieDtos = movies.Select(m => new MovieDto
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            DurationMinutes = m.DurationMinutes,
            SessionTimes = m.Sessions.Select(s => s.StartTime.ToString("o")).ToList()
        });
        return Ok(movieDtos);
    }

    /// <summary>
    /// Film başlığına göre arama yapar.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> SearchMovies([FromQuery] string title)
    {
        var movies = await _movieService.SearchMoviesAsync(title);
        var movieDtos = movies.Select(m => new MovieDto
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            DurationMinutes = m.DurationMinutes,
            SessionTimes = m.Sessions.Select(s => s.StartTime.ToString("o")).ToList()
        });
        return Ok(movieDtos);
    }

    /// <summary>
    /// Film detayını seans ve boş koltuk bilgileriyle getirir.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDetailDto>> GetMovie(int id)
    {
        var movie = await _movieService.GetMovieByIdAsync(id);
        if (movie == null) return NotFound();

        var detail = new MovieDetailDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Description = movie.Description,
            DurationMinutes = movie.DurationMinutes,
            Sessions = movie.Sessions.Select(s => new MovieSessionDto
            {
                Id = s.Id,
                StartTime = s.StartTime,
                HallName = s.HallName,
                ReservedSeats = s.Seats.Count(seat => seat.IsReserved),
                AvailableSeats = s.Seats.Count(seat => !seat.IsReserved)
            }).ToList()
        };

        return Ok(detail);
    }

    // Yeni film kaydı oluşturur
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(Movie movie)
    {
        var createdMovie = await _movieService.CreateMovieAsync(movie);
        var movieDto = new MovieDto
        {
            Id = createdMovie.Id,
            Title = createdMovie.Title,
            Description = createdMovie.Description,
            DurationMinutes = createdMovie.DurationMinutes,
            SessionTimes = createdMovie.Sessions?.Select(s => s.StartTime.ToString("o")).ToList() ?? new List<string>()
        };
        return CreatedAtAction(nameof(GetMovie), new { id = createdMovie.Id }, movieDto);
    }

    // Film bilgilerini günceller
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, Movie movie)
    {
        if (id != movie.Id) return BadRequest();
        await _movieService.UpdateMovieAsync(movie);
        return NoContent();
    }

    // Film kaydını siler
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await _movieService.DeleteMovieAsync(id);
        return NoContent();
    }
}