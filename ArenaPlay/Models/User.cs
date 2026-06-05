using Microsoft.AspNetCore.Identity;
namespace ArenaPlay.Models;

public class User : IdentityUser
{
    public string? Nickname { get; set; }
    public DateTime RegisteredAt { get; set; }
    public List<Participant>? Participants { get; set; }
}