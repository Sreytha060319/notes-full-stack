// Models/User.cs
using System.ComponentModel.DataAnnotations;
namespace backend.Models;
public class User
{
    [Key]
    [MaxLength(36)]  // For char(36)
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}