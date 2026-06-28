using CinemaReservation.Models;

namespace CinemaReservation.Services;

// Seans yönetimi için gerekli operasyonların arayüzü
public interface ISessionService
{
    Task<IEnumerable<Session>> GetAllSessionsAsync();
    Task<Session?> GetSessionByIdAsync(int id);
    Task<IEnumerable<Session>> GetUpcomingSessionsAsync();
    Task<Session> CreateSessionAsync(Session session);
    Task UpdateSessionAsync(Session session);
    Task DeleteSessionAsync(int id);
    Task<IEnumerable<Seat>> GetSeatsBySessionIdAsync(int sessionId);
}