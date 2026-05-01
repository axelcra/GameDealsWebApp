using GameDealsWebApp.Models;
using GameDealsWebApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GameDealsWebApp.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private static bool _isAuthenticated = false;
    private static bool _isAdmin = false;
    private static User? _currentUser = null;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public bool IsAuthenticated() => _isAuthenticated;
    public bool IsAdmin() => _isAdmin;
    public User? GetCurrentUser() => _currentUser;
    public void SetAuth(bool value)
    {
        _isAuthenticated = value;
        if (!value)
        {
            _isAdmin = false;
            _currentUser = null;
        }
    }

    public async Task<bool> Login(string email, string password)
    {
        // Check admin credentials first
        var adminEmail = _config["AdminCredentials:Email"];
        var adminPassword = _config["AdminCredentials:Password"];

        if (email == adminEmail && password == adminPassword)
        {
            _isAuthenticated = true;
            _isAdmin = true;
            return true;
        }

        // Regular user login
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return false;

        var validPassword = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        if (!validPassword) return false;

        _isAuthenticated = true;
        _isAdmin = false;
        _currentUser = user;
        return true;
    }

    public async Task Register(string email, string password, string name)
    {
        var user = new User
        {
            UserId = Guid.NewGuid().ToString(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Name = name
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }

    public async Task<string> CurrentState()
    {
        return _isAuthenticated ? "Authenticated" : "Not Authenticated" + (_isAdmin ? " (Admin)" : "") + (_currentUser != null ? $" ({_currentUser.Name})" : "");
    }
}