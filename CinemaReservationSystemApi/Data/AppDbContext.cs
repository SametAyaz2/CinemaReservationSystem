using Microsoft.EntityFrameworkCore;
using CinemaReservation.Models;

namespace CinemaReservation.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Movie - Session (1:N)
        modelBuilder.Entity<Session>()
            .HasOne(s => s.Movie)
            .WithMany(m => m.Sessions)
            .HasForeignKey(s => s.MovieId);

        // Session - Seat (1:N)
        modelBuilder.Entity<Seat>()
            .HasOne(s => s.Session)
            .WithMany(sn => sn.Seats)
            .HasForeignKey(s => s.SessionId);

        // Seat - Reservation (1:1)
        modelBuilder.Entity<Seat>()
            .HasOne(s => s.Reservation)
            .WithOne(r => r.Seat)
            .HasForeignKey<Reservation>(r => r.SeatId);
    }
}
