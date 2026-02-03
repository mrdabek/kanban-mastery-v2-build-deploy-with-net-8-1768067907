using System.ComponentModel.DataAnnotations;

namespace KanbanAPI.Models;

public class Column
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public int Position { get; set; }
    
    public int BoardId { get; set; }
    public virtual Board Board { get; set; } = null!;
    
    public virtual ICollection<Card> Cards { get; set; } = new List<Card>();
    
    
}