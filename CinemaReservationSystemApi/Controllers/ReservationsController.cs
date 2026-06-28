using CinemaReservation.Models;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CinemaReservation.Controllers;

// Rezervasyon işlemlerini dış dünyaya açan API kontrolcüsü
[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    /// <summary> Mevcut tüm rezervasyonları listeler </summary>
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetReservations() => 
        Ok(await _reservationService.GetAllReservationsAsync());

    /// <summary> Yeni bir rezervasyon oluşturur (Koltuk kontrolü içerir) </summary>
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Reservation>> CreateReservation([FromBody] ReservationRequest request)
    {
        var customerName = User.FindFirstValue(ClaimTypes.Name) ?? request.Name;
        var customerEmail = User.FindFirstValue(ClaimTypes.Email) ?? request.Email;

        var reservation = await _reservationService.MakeReservationAsync(request.SeatId, customerName, customerEmail);
        return Ok(reservation);
    }

    /// <summary> Rezervasyonu iptal eder ve koltuğu serbest bırakır </summary>
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelReservation(int id)
    {
        await _reservationService.CancelReservationAsync(id);
        return NoContent();
    }
}