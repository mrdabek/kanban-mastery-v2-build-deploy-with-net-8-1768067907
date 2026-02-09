using Microsoft.AspNetCore.Identity;

namespace KanbanAPI.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<BoardMember> BoardMemberships { get; set; } = new List<BoardMember>();

}