using System.ComponentModel.DataAnnotations;

namespace KanbanAPI.Models;

public class BoardMember
{
    public int Id { get; set; }
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
        
    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;
    
    [Required]
    public BoardRole Role { get; set; } = BoardRole.Member;
    
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    
}