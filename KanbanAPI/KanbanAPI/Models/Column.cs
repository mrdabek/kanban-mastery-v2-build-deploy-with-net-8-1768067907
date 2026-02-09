using System.ComponentModel.DataAnnotations;

namespace KanbanAPI.Models;

public class Column
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Range(0, int.MaxValue, ErrorMessage = "Position must be non-negative")]
    public int Position { get; set; }
    
    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;
    
    public ICollection<Card> Cards { get; set; } = new List<Card>();
    
}