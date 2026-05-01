using System.ComponentModel.DataAnnotations;

namespace GameDealsWebApp.Models;
    // This is the model for developer submissions. it stores the information from the form as well as approval status.
public class GameSubmission
{
    [Key]
    public int Id { get; set; }
    public string? UserId { get; set; } = string.Empty;
    public User? User { get; set; }
    public string GameName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DemoLinks { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Pending;
}

public enum SubmissionStatus
{
    Pending,
    Approved,
    Rejected
}