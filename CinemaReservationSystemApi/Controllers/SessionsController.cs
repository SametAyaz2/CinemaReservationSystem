using CinemaReservation.Models;
using CinemaReservation.Models.Dtos;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaReservation.Controllers;

// Seans operasyonlarını yöneten API kontrolcüsü
[ApiController]
[Route("api/[controller]")]
public class SessionsController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionsController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    /// <summary> Tüm seansları listeler </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Session>>> GetSessions() => 
        Ok(await _sessionService.GetAllSessionsAsync());

    /// <summary> ID'ye göre seans detayını getirir </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Session>> GetSession(int id)
    {
        var session = await _sessionService.GetSessionByIdAsync(id);
        return session == null ? NotFound() : Ok(session);
    }

    /// <summary> Belirli bir seanstaki tüm koltukları ve doluluk durumlarını listeler </summary>
    [HttpGet("{id}/seats")]
    public async Task<ActionResult<IEnumerable<SeatDto>>> GetSeats(int id)
    {
        var seats = await _sessionService.GetSeatsBySessionIdAsync(id);
        var seatDtos = seats.Select(s => new SeatDto 
        { 
            Id = s.Id, 
            RowNumber = s.RowNumber, 
            SeatNumber = s.SeatNumber, 
            IsReserved = s.IsReserved 
        });
        return Ok(seatDtos);
    }

    /// <summary> Gelecekteki seansları listeler </summary>
    [HttpGet("upcoming")]
    public async Task<ActionResult<IEnumerable<SessionSummaryDto>>> GetUpcomingSessions()
    {
        var sessions = await _sessionService.GetUpcomingSessionsAsync();
        var sessionDtos = sessions.Select(s => new SessionSummaryDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            MovieTitle = s.Movie?.Title ?? string.Empty,
            StartTime = s.StartTime,
            HallName = s.HallName,
            ReservedSeats = s.Seats.Count(seat => seat.IsReserved),
            AvailableSeats = s.Seats.Count(seat => !seat.IsReserved)
        });
        return Ok(sessionDtos);
    }

    /// <summary> Yeni bir seans oluşturur </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Session>> PostSession(Session session)
    {
        var createdSession = await _sessionService.CreateSessionAsync(session);
        return CreatedAtAction(nameof(GetSession), new { id = createdSession.Id }, createdSession);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSession(int id, Session session)
    {
        if (id != session.Id) return BadRequest();
        await _sessionService.UpdateSessionAsync(session);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        await _sessionService.DeleteSessionAsync(id);
        return NoContent();
    }
}