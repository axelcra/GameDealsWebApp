using GameDealsWebApp.Data;
using GameDealsWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GameDealsWebApp.Services;

public class SubmissionService
{
    private readonly AppDbContext _db;

    public SubmissionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddSubmission(string? userId, string gameName, string description, string demoLinks)
    {
        var submission = new GameSubmission
        {
            UserId = userId,
            GameName = gameName,
            Description = description,
            DemoLinks = demoLinks,
            SubmittedAt = DateTime.UtcNow
        };
        _db.GameSubmissions.Add(submission);
        await _db.SaveChangesAsync();
    }

    public async Task<List<GameSubmission>> GetAllSubmissions()
    {
        return await _db.GameSubmissions
            .Include(s => s.User)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();
    }
    public async Task ApproveSubmission(int id)
    {
        var submission = await _db.GameSubmissions.FindAsync(id);
        if (submission == null) return;
        submission.Status = SubmissionStatus.Approved;
        await _db.SaveChangesAsync();
    }

    public async Task RejectSubmission(int id)
    {
        var submission = await _db.GameSubmissions.FindAsync(id);
        if (submission == null) return;
        submission.Status = SubmissionStatus.Rejected;
        await _db.SaveChangesAsync();
    }

    public async Task<List<GameSubmission>> GetApprovedSubmissions()
    {
        return await _db.GameSubmissions
            .Include(s => s.User)
            .Where(s => s.Status == SubmissionStatus.Approved)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();
    }
}