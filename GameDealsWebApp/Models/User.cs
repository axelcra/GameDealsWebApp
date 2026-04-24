using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameDealsWebApp.Models;

public class User
{
    [JsonPropertyName("Email")]
    public string Email { get; set; }
    
    [Key]
    public string UserId { get; set; } = string.Empty;
    
    [JsonPropertyName("PasswordHash")]
    public string PasswordHash { get; set; }
    
    [JsonPropertyName("Name")]
    public string Name { get; set; }
    
    [JsonPropertyName("Submissions")]
    public ICollection<GameSubmission> Submissions { get; set; } = new List<GameSubmission>();
    
    [JsonPropertyName("Id")]
    public int Id { get; set; } 
    
    
}