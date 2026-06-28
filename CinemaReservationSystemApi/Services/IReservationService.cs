using CinemaReservation.Models;

namespace CinemaReservation.Services;

// Rezervasyon işlemleri için gerekli operasyonların arayüzü
public interface IReservationService
{
    Task<Reservation> MakeReservationAsync(int seatId, string customerName, string customerEmail);
    Task<IEnumerable<Reservation>> GetAllReservationsAsync();
    Task<IEnumerable<Reservation>> GetReservationsByEmailAsync(string email);
    Task CancelReservationAsync(int reservationId);
}