using ArenaPlay.Models;

namespace ArenaPlay.ViewModels.Tournaments;

public class TournamentDetailsViewModel
{
    public Tournament Tournament { get; set; } = null!;
    public List<Participant> Participants { get; set; } = new();
    public List<Match> Matches { get; set; } = new();
    public bool IsUserRegistered { get; set; }
}