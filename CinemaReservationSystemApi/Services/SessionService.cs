using CinemaReservation.Data;
using CinemaReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaReservation.Services;

// Seans verilerini ve otomatik koltuk üretimini yöneten servis sınıfı
public class SessionService : ISessionService
{
    private readonly AppDbContext _context;

    public SessionService(AppDbContext context)
    {
        _context = context;
    }

    // Tüm seansları bağlı koltuk ve film bilgileriyle getirir
    public async Task<IEnumerable<Session>> GetAllSessionsAsync() => 
        await _context.Sessions
            .Include(s => s.Movie)
            .Include(s => s.Seats)
            .ToListAsync();

    // Belirli bir seansı detaylarıyla getirir
    public async Task<Session?> GetSessionByIdAsync(int id) => 
        await _context.Sessions
            .Include(s => s.Movie)
            .Include(s => s.Seats)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<IEnumerable<Session>> GetUpcomingSessionsAsync() =>
        await _context.Sessions
            .Where(s => s.StartTime > DateTime.UtcNow)
            .Include(s => s.Movie)
            .Include(s => s.Seats)
            .ToListAsync();

    // Yeni seans ekler ve seans için otomatik koltuklar üretir
    public async Task<Session> CreateSessionAsync(Session session)
    {
        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();

        // İş Kuralı: Seans oluşturulduğunda otomatik olarak 10 adet boş koltuk ekle
        for (int i = 1; i <= 10; i++)
        {
            _context.Seats.Add(new Seat
            {
                SessionId = session.Id,
                RowNumber = "A",
                SeatNumber = i.ToString(),
                IsReserved = false
            });
        }
        await _context.SaveChangesAsync();
        
        return session;
    }

    public async Task UpdateSessionAsync(Session session)
    {
        _context.Entry(session).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSessionAsync(int id)
    {
        var session = await _context.Sessions.FindAsync(id);
        if (session != null)
        {
            _context.Sessions.Remove(session);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Seat>> GetSeatsBySessionIdAsync(int sessionId)
    {
        return await _context.Seats
            .Where(s => s.SessionId == sessionId)
            .ToListAsync();
    }
}