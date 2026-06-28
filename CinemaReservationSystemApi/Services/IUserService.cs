using CinemaReservation.Models;

namespace CinemaReservation.Services;

public interface IUserService
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUsernameAsync(string username);
    Task<User> RegisterAsync(RegisterDto registerDto, string role = "Customer");
    Task<UserDto?> AuthenticateAsync(string email, string password);
    string GenerateJwtToken(User user);
}