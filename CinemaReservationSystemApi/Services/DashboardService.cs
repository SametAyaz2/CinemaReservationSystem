using CinemaReservation.Data;
using CinemaReservation.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CinemaReservation.Services;

/// <summary>
/// Dashboard istatistiklerini hesaplayan servis.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatisticsDto> GetStatisticsAsync()
    {
        var totalMovies = await _context.Movies.CountAsync();
        var totalSessions = await _context.Sessions.CountAsync();
        var totalReservations = await _context.Reservations.CountAsync();
        var totalSeats = await _context.Seats.CountAsync();
        var reservedSeats = await _context.Seats.CountAsync(s => s.IsReserved);
        var freeSeats = totalSeats - reservedSeats;

        return new DashboardStatisticsDto
        {
            TotalMovies = totalMovies,
            TotalSessions = totalSessions,
            TotalReservations = totalReservations,
            FreeSeats = freeSeats,
            ReservedSeats = reservedSeats
        };
    }
}