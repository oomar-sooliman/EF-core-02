using System;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<OrganizerProfile> Profiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(@"Server=.;Database=EFCoreEventHub;Trusted_Connection=True;TrustServerCertificate=True;");

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // OrganizerProfile
        modelBuilder.Entity<OrganizerProfile>()
            .HasKey(p => p.OrganizerId);

        modelBuilder.Entity<OrganizerProfile>()
            .HasOne(p => p.Organizer)
            .WithOne(o => o.Profile)
            .HasForeignKey<OrganizerProfile>(p => p.OrganizerId);

        // Badge
        modelBuilder.Entity<Badge>()
            .HasOne(b => b.Attendee)
            .WithOne(a => a.Badge)
            .HasForeignKey<Badge>(b => b.AttendeeId);

        // Owned Type
        modelBuilder.Entity<Attendee>()
            .OwnsOne(a => a.Address);

        // Apply Configurations
        modelBuilder.ApplyConfiguration(new EventConfig());
        modelBuilder.ApplyConfiguration(new RegistrationConfig());
    }
}