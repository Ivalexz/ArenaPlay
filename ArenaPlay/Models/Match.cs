namespace ArenaPlay.Models;

public class Match
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public int WhitePlayerId { get; set; }
    public int BlackPlayerId { get; set; }
    public MatchResult Result { get; set; }
    public FinishReason FinishReason { get; set; }
    public int RoundNumber { get; set; }

    public Tournament? Tournament { get; set; }
    public Participant? WhitePlayer { get; set; }
    public Participant? BlackPlayer { get; set; }
}

public enum MatchResult
{
    WhiteWins, 
    BlackWins, 
    Draw, 
    Ongoing
}

public enum FinishReason
{
    Checkmate, 
    GiveUp,
    Timeout, 
    DrawAgreement, 
    Ongoing
}