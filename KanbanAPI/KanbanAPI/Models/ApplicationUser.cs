using Microsoft.AspNetCore.Identity;

namespace KanbanAPI.Models;

public class ApplicationUser : IdentityUser
{
    public virtual ICollection<BoardMember> BoardMemberships { get; set; } = new List<BoardMember>()
        
}