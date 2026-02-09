using System.ComponentModel.DataAnnotations;

namespace KanbanAPI.Models;

public class Card
{
    public int Id { get; set; }
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; } 
    
    [Range(0, int.MaxValue, ErrorMessage = "Position must be non-negative")]
    public int Position    { get; set; }
    
    public int ColumnId {get; set; }
    public Column Column { get; set; } = null!;
    
    public string? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedBy {get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } 
    
    public DateTime? DueDate { get; set; }
}