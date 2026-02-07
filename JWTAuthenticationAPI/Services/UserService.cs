using JWTAuthenticationAPI.Data;
using JWTAuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthenticationAPI.Services
{
    public interface IUserService
    {
        Task<User?> ValidateCredentialsAsync(string username, string password);
        Task<User?> GetUserByIdAsync(int userId);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<bool> CreateUserAsync(string username, string password, string email, string role = "User");
        Task UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiryTime);
        Task<User?> GetUserByRefreshTokenAsync(string refreshToken);
        Task RevokeRefreshTokenAsync(int userId);
    }

    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<UserService> _logger;

        public UserService(AppDbContext context, IPasswordHasher passwordHasher, ILogger<UserService> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<User?> ValidateCredentialsAsync(string username, string password)
        {
            var user = await GetUserByUsernameAsync(username);

            if (user == null || !user.IsActive)
            {
                _logger.LogWarning("Login attempt failed for user: {Username}", username);
                return null;
            }

            if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid password for user: {Username}", username);
                return null;
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> CreateUserAsync(string username, string password, string email, string role = "User")
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return false;
            }

            var user = new User
            {
                Username = username,
                PasswordHash = _passwordHasher.HashPassword(password),
                Email = email,
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("New user created: {Username}", username);
            return true;
        }

        public async Task UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiryTime)
        {
            var user = await GetUserByIdAsync(userId);
            if (user != null)
            {
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = expiryTime;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<User?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken &&
                                         u.RefreshTokenExpiryTime > DateTime.UtcNow);
        }

        public async Task RevokeRefreshTokenAsync(int userId)
        {
            var user = await GetUserByIdAsync(userId);
            if (user != null)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = null;
                await _context.SaveChangesAsync();
            }
        }
    }
}
