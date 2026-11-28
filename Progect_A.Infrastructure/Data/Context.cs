using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Model;

namespace Progect_A.Infrastructure.Data;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }

    public DbSet<Conference> Conferences => Set<Conference>();
    public DbSet<ConferenceStatus> ConferenceStatuses => Set<ConferenceStatus>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Committee> Committees => Set<Committee>();
    public DbSet<CommitteeMembership> CommitteeMemberships =>
        Set<CommitteeMembership>();
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Organization> Organizations => Set<Organization>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Статус — конференции: один ко многим.
        modelBuilder.Entity<Conference>()
            .HasOne(conference => conference.Status)
            .WithMany(status => status.Conferences)
            .HasForeignKey(conference => conference.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Конференции — площадки: многие ко многим.
        modelBuilder.Entity<Conference>()
            .HasMany(conference => conference.Venues)
            .WithMany(venue => venue.Conferences)
            .UsingEntity("ConferenceVenues");

        // Конференция — комитеты: один ко многим.
        modelBuilder.Entity<Committee>()
            .HasOne(committee => committee.Conference)
            .WithMany(conference => conference.Committees)
            .HasForeignKey(committee => committee.ConferenceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Комитет — записи об участии: один ко многим.
        modelBuilder.Entity<CommitteeMembership>()
            .HasOne(membership => membership.Committee)
            .WithMany(committee => committee.Memberships)
            .HasForeignKey(membership => membership.CommitteeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Человек — записи об участии: один ко многим.
        modelBuilder.Entity<CommitteeMembership>()
            .HasOne(membership => membership.Person)
            .WithMany(person => person.Memberships)
            .HasForeignKey(membership => membership.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Организация — люди: один ко многим, организация необязательна.
        modelBuilder.Entity<Person>()
            .HasOne(person => person.Organization)
            .WithMany(organization => organization.Persons)
            .HasForeignKey(person => person.OrganizationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}