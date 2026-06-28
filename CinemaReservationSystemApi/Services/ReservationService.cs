using CinemaReservation.Data;
using CinemaReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaReservation.Services;

// Rezervasyon işlemlerini yöneten servis sınıfı
public class ReservationService : IReservationService
{
    private readonly AppDbContext _context;

    // Veritabanı bağlamını Dependency Injection ile alıyoruz
    public ReservationService(AppDbContext context)
    {
        _context = context;
    }

    // Yeni bir rezervasyon oluşturma işlemi
    public async Task<Reservation> MakeReservationAsync(int seatId, string customerName, string customerEmail)
    {
        // Çakışmaları önlemek için veritabanı işlemi bir transaction (işlem kümesi) içinde başlatılır
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // İlgili koltuğun veritabanında mevcut olup olmadığını kontrol et
            var seat = await _context.Seats
                .FirstOrDefaultAsync(s => s.Id == seatId);

            if (seat == null)
                throw new Exception("Seçilen koltuk bulunamadı.");

            // Koltuğun zaten rezerve edilip edilmediğini kontrol et (İş kuralı)
            if (seat.IsReserved)
                throw new Exception("Bu koltuk zaten başka bir müşteri tarafından rezerve edilmiş.");

            // Yeni rezervasyon nesnesini hazırla
            var reservation = new Reservation
            {
                SeatId = seatId,
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                ReservationTime = DateTime.Now
            };

            // Koltuğu rezerve edilmiş olarak işaretle
            seat.IsReserved = true;

            // Değişiklikleri veritabanına ekle ve kaydet
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            // İşlem başarılıysa transaction'ı onayla
            await transaction.CommitAsync();
            return reservation;
        }
        catch (Exception)
        {
            // Bir hata oluşursa yapılan tüm değişiklikleri geri al
            await transaction.RollbackAsync();
            throw;
        }
    }

    // Tüm rezervasyonları ilişkili koltuk bilgileriyle birlikte getirir
    public async Task<IEnumerable<Reservation>> GetAllReservationsAsync() => 
        await _context.Reservations.Include(r => r.Seat).ToListAsync();

    public async Task<IEnumerable<Reservation>> GetReservationsByEmailAsync(string email) =>
        await _context.Reservations
            .Include(r => r.Seat)
            .Where(r => r.CustomerEmail == email)
            .ToListAsync();

    // Rezervasyon iptal etme ve koltuğu serbest bırakma
    public async Task CancelReservationAsync(int reservationId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var reservation = await _context.Reservations.Include(r => r.Seat).FirstOrDefaultAsync(r => r.Id == reservationId);
            if (reservation == null) throw new Exception("Rezervasyon bulunamadı.");

            if (reservation.Seat != null)
            {
                reservation.Seat.IsReserved = false;
            }

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}