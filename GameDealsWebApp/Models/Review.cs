using System.ComponentModel.DataAnnotations;
using GameDealsWebApp.Models;

namespace GameDealsWebApp.Models;

using System.Text.Json.Serialization;

public class Review
{
    [Key]
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string GameId { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    

}