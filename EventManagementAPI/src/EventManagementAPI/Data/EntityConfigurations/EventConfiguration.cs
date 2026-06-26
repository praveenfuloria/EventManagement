using EventManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagementAPI.Data.EntityConfigurations;

/// <summary>
/// Fluent API configuration for Event entity
/// Follows clean architecture by isolating configuration concerns
/// </summary>
public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        // Table configuration
        builder.ToTable("Events", "dbo");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Properties
        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnName("Title")
            .HasColumnType("TEXT");

        builder.Property(e => e.Description)
            .HasMaxLength(2000)
            .HasColumnName("Description")
            .HasColumnType("TEXT");

        builder.Property(e => e.StartDate)
            .IsRequired()
            .HasColumnName("StartDate")
            .HasColumnType("DATETIME2");

        builder.Property(e => e.EndDate)
            .IsRequired()
            .HasColumnName("EndDate")
            .HasColumnType("DATETIME2");

        builder.Property(e => e.Location)
            .HasMaxLength(500)
            .HasColumnName("Location")
            .HasColumnType("TEXT");

        builder.Property(e => e.MaxAttendees)
            .HasColumnName("MaxAttendees")
            .HasColumnType("INTEGER");

        builder.Property(e => e.CurrentAttendees)
            .IsRequired()
            .HasDefaultValue(0)
            .HasColumnName("CurrentAttendees")
            .HasColumnType("INTEGER");

        builder.Property(e => e.OrganizerId)
            .HasColumnName("OrganizerId")
            .HasColumnType("INTEGER");

        builder.Property(e => e.Status)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Scheduled")
            .HasColumnName("Status")
            .HasColumnType("TEXT");

        // Audit properties
        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnName("CreatedAt")
            .HasColumnType("DATETIME2");

        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .HasColumnName("UpdatedAt")
            .HasColumnType("DATETIME2");

        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false)
            .HasColumnName("IsDeleted")
            .HasColumnType("INTEGER");

        builder.Property(e => e.DeletedAt)
            .HasColumnName("DeletedAt")
            .HasColumnType("DATETIME2");

        // Relationships
        builder.HasOne(e => e.Organizer)
            .WithMany(u => u.OrganizedEvents)
            .HasForeignKey(e => e.OrganizerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.Bookings)
            .WithOne(b => b.Event)
            .HasForeignKey(b => b.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(e => e.OrganizerId).HasDatabaseName("IX_Events_OrganizerId");
        builder.HasIndex(e => e.Status).HasDatabaseName("IX_Events_Status");
        builder.HasIndex(e => e.IsDeleted).HasDatabaseName("IX_Events_IsDeleted");
        builder.HasIndex(e => new { e.StartDate, e.EndDate }).HasDatabaseName("IX_Events_DateRange");

        // Query filters (soft delete)
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
