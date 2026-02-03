using System.ComponentModel.DataAnnotations;

namespace KanbanAPI.Models;

public class BoardMember
{
    public int Id { get; set; }
    
    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser User { get; set; } = null!;
        
    public int BoardId { get; set; }
    public virtual Board Board { get; set; } = null!;
    
    [Required]
    [StringLength(50)]
    public string Role { get; set; } = "Member";
    
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    
}