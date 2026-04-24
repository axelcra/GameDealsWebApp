using GameDealsWebApp.Models;
using GameDealsWebApp.Data;
using Microsoft.EntityFrameworkCore;

namespace GameDealsWebApp.Services;

public class ReviewService
{
    private readonly AppDbContext _db;

    public ReviewService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Review>> GetReviewsForGame(string gameId)
    {
        return await _db.Reviews
            .Include(r => r.User)
            .Where(r => r.GameId == gameId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task AddReview(string gameId, string userId, string comment)
    {
        var review = new Review
        {
            GameId = gameId,
            UserId = userId,
            Comment = comment
        };
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
    }
    public async Task DeleteReview(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return;
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
    }
}