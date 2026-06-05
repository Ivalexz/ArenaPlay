namespace ArenaPlay.Models;

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxParticipants { get; set; }
    public TournamentStatus Status { get; set; }
    public TimeControl TimeControl { get; set; }

    public List<Participant> Participants { get; set; } = new();
    public List<Match> Matches { get; set; } = new();
}

public enum TournamentStatus
{
    Await, 
    Active, 
    Finished, 
    Canceled
}

public enum TimeControl
{
    Bullet, // <=3
    Blitz, // <=10
    Rapid, // 10-60
    Classical // 60+
}
