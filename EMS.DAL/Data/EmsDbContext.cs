using EMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EMS.DAL.Data;

public class EmsDbContext(DbContextOptions<EmsDbContext> options) : DbContext(options)
{
    public DbSet<UserInfo> Users => Set<UserInfo>();
    public DbSet<EventDetails> Events => Set<EventDetails>();
    public DbSet<SessionInfo> Sessions => Set<SessionInfo>();
    public DbSet<SpeakersDetails> Speakers => Set<SpeakersDetails>();
    public DbSet<ParticipantEventDetails> ParticipantEvents => Set<ParticipantEventDetails>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SessionInfo>()
            .HasOne(s => s.Event)
            .WithMany(e => e.Sessions)
            .HasForeignKey(s => s.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SessionInfo>()
            .HasOne(s => s.Speaker)
            .WithMany(sp => sp.Sessions)
            .HasForeignKey(s => s.SpeakerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ParticipantEventDetails>()
            .HasOne(pe => pe.Participant)
            .WithMany(u => u.ParticipantEvents)
            .HasForeignKey(pe => pe.ParticipantEmailId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ParticipantEventDetails>()
            .HasOne(pe => pe.Event)
            .WithMany(e => e.ParticipantEvents)
            .HasForeignKey(pe => pe.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ParticipantEventDetails>()
            .HasIndex(pe => new { pe.ParticipantEmailId, pe.EventId })
            .IsUnique();

        modelBuilder.Entity<UserInfo>().HasData(new UserInfo
        {
            EmailId = "admin@upgrad.com",
            UserName = "System Admin",
            Role = "Admin",
            Password = "Admin@123"
        });
    }
}
