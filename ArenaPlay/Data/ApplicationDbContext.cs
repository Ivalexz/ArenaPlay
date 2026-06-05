using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ArenaPlay.Models;
using Microsoft.EntityFrameworkCore;


namespace ArenaPlay.Data;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Match> Matches => Set<Match>();
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Match>()
            .HasOne(m => m.WhitePlayer)
            .WithMany()
            .HasForeignKey(m => m.WhitePlayerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Match>()
            .HasOne(m => m.BlackPlayer)
            .WithMany()
            .HasForeignKey(m => m.BlackPlayerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Participant>()
            .HasOne(p => p.Tournament)
            .WithMany(t => t.Participants)
            .HasForeignKey(p => p.TournamentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
    
}