using CinemaReservation.Models.Dtos;

namespace CinemaReservation.Services;

/// <summary>
/// Dashboard istatistiklerinin sağlandığı servis arayüzüdür.
/// </summary>
public interface IDashboardService
{
    Task<DashboardStatisticsDto> GetStatisticsAsync();
}