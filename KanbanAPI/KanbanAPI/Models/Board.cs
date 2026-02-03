using System.ComponentModel.DataAnnotations;

namespace  KanbanAPI.Models
{
    public class Board
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<Column> Columns { get; set; } = new List<Column>();
        public virtual ICollection<BoardMember> Members { get; set; } = new List<BoardMember>();
        

    }
}