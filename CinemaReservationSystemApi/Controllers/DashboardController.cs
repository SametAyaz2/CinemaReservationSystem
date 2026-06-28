using CinemaReservation.Models.Dtos;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaReservation.Controllers;

/// <summary>
/// Dashboard için istatistiksel veriler sağlayan kontrolcü.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Sistemin genel istatistiklerini getirir.
    /// </summary>
    [HttpGet("statistics")]
    public async Task<ActionResult<DashboardStatisticsDto>> GetStatistics()
    {
        var statistics = await _dashboardService.GetStatisticsAsync();
        return Ok(statistics);
    }
}