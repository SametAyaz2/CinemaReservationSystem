using CinemaReservation.Models.Dtos;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CinemaReservation.Controllers;

/// <summary>
/// Kullanıcıya özel işlemleri sağlayan kontrolcü.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public UsersController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    /// <summary>
    /// Giriş yapan kullanıcının rezervasyon geçmişini getirir.
    /// </summary>
    [Authorize]
    [HttpGet("me/reservations")]
    public async Task<ActionResult<IEnumerable<ReservationHistoryDto>>> GetMyReservations()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
        {
            return Unauthorized();
        }

        var reservations = await _reservationService.GetReservationsByEmailAsync(email);
        var reservationDtos = reservations.Select(r => new ReservationHistoryDto
        {
            Id = r.Id,
            SeatId = r.SeatId,
            RowNumber = r.Seat?.RowNumber ?? string.Empty,
            SeatNumber = r.Seat?.SeatNumber ?? string.Empty,
            SessionId = r.Seat?.SessionId ?? 0,
            ReservationTime = r.ReservationTime,
            CustomerName = r.CustomerName,
            CustomerEmail = r.CustomerEmail
        });

        return Ok(reservationDtos);
    }
}