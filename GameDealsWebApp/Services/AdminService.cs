using GameDealsWebApp.Models;
using GameDealsWebApp.Data;
using Microsoft.EntityFrameworkCore;

namespace GameDealsWebApp.Services;

public class AdminService
{
    private readonly AppDbContext _db;

    public AdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<User>> GetAllUsers()
    {
        return await _db.Users
            .Include(u => u.Submissions)
            .ToListAsync();
    }

    public async Task DeleteUser(string userId)
    {
        var user = await _db.Users
            .Include(u => u.Submissions)
            .FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return;
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
    }
}