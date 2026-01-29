// Models/Note.cs
using System.ComponentModel.DataAnnotations;

namespace backend.Models;
public class Note
{
    [Key]
    [MaxLength(36)]  // For char(36)
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [MaxLength(36)]  // For char(36)
    public string UserId { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    public string Content { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public User User { get; set; } = null!;
}