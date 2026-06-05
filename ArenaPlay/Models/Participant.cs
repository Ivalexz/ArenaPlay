namespace ArenaPlay.Models;

public class Participant
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public User? User { get; set; }    
    public string Nickname { get; set; } = string.Empty;
    public int Rating { get; set; }
    public decimal Score { get; set; } // 0, 0.5, 1

    public Tournament? Tournament { get; set; }
}