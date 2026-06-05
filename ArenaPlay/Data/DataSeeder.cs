using ArenaPlay.Models;
using Microsoft.AspNetCore.Identity;

namespace ArenaPlay.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, UserManager<User> userManager)
    {
        if (context.Tournaments.Any()) return; // якщо дані вже є — не сідимо

        // ==================== USERS ====================
        var users = new List<User>
        {
            new User { UserName = "magnus", Email = "magnus@chess.com", Nickname = "MagnusCarlsen", RegisteredAt = DateTime.UtcNow.AddYears(-10) },
            new User { UserName = "hikaru", Email = "hikaru@chess.com", Nickname = "HikaruNakamura", RegisteredAt = DateTime.UtcNow.AddYears(-8) },
            new User { UserName = "fabiano", Email = "fabiano@chess.com", Nickname = "FabianoCaruana", RegisteredAt = DateTime.UtcNow.AddYears(-7) },
            new User { UserName = "ding", Email = "ding@chess.com", Nickname = "DingLiren", RegisteredAt = DateTime.UtcNow.AddYears(-6) }
        };

        foreach (var user in users)
        {
            await userManager.CreateAsync(user, "Password123!");
        }

        // ==================== TOURNAMENT ====================
        var tournament = new Tournament
        {
            Name = "ArenaPlay Blitz Cup",
            StartDate = DateTime.UtcNow.AddDays(-2),
            EndDate = DateTime.UtcNow.AddDays(5),
            MaxParticipants = 8,
            Status = TournamentStatus.Active,
            TimeControl = TimeControl.Blitz,
        };

        context.Tournaments.Add(tournament);
        await context.SaveChangesAsync();

        // ==================== PARTICIPANTS ====================
        var participants = new List<Participant>
        {
            new Participant { TournamentId = tournament.Id, UserId = users[0].Id, Nickname = "MagnusCarlsen", Rating = 2850, Score = 1.5m },
            new Participant { TournamentId = tournament.Id, UserId = users[0].Id, Nickname = "HikaruNakamura", Rating = 2780, Score = 1.0m },
            new Participant { TournamentId = tournament.Id, UserId = users[0].Id, Nickname = "FabianoCaruana", Rating = 2800, Score = 0.5m },
            new Participant { TournamentId = tournament.Id, UserId = users[0].Id, Nickname = "DingLiren", Rating = 2810, Score = 0.0m },
        };

        context.Participants.AddRange(participants);
        await context.SaveChangesAsync();

        // ==================== MATCHES ====================
        var matches = new List<Match>
        {
            new Match
            {
                TournamentId = tournament.Id,
                WhitePlayerId = participants[0].Id, // Magnus
                BlackPlayerId = participants[1].Id, // Hikaru
                Result = MatchResult.WhiteWins,
                FinishReason = FinishReason.Checkmate,
                RoundNumber = 1,
            },
            new Match
            {
                TournamentId = tournament.Id,
                WhitePlayerId = participants[2].Id, // Fabiano
                BlackPlayerId = participants[3].Id, // Ding
                Result = MatchResult.Draw,
                FinishReason = FinishReason.DrawAgreement,
                RoundNumber = 1,
            },
            new Match
            {
                TournamentId = tournament.Id,
                WhitePlayerId = participants[1].Id, // Hikaru
                BlackPlayerId = participants[2].Id, // Fabiano
                Result = MatchResult.BlackWins,
                FinishReason = FinishReason.GiveUp,
                RoundNumber = 2,
            },
            new Match
            {
                TournamentId = tournament.Id,
                WhitePlayerId = participants[3].Id, // Ding
                BlackPlayerId = participants[0].Id, // Magnus
                Result = MatchResult.WhiteWins,
                FinishReason = FinishReason.Timeout,
                RoundNumber = 2,
            },
        };

        context.Matches.AddRange(matches);
        await context.SaveChangesAsync();
    }
}