using EventManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagementAPI.Data.EntityConfigurations;

/// <summary>
/// Fluent API configuration for Booking entity
/// </summary>
public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        // Table configuration
        builder.ToTable("Bookings", "dbo");

        // Primary Key
        builder.HasKey(b => b.Id);

        // Foreign Keys
        builder.HasKey(b => b.Id);

        builder.Property(b => b.UserId)
            .IsRequired()
            .HasColumnName("UserId")
            .HasColumnType("INTEGER");

        builder.Property(b => b.EventId)
            .IsRequired()
            .HasColumnName("EventId")
            .HasColumnType("INTEGER");

        // Properties
        builder.Property(b => b.Status)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Confirmed")
            .HasColumnName("Status")
            .HasColumnType("TEXT");

        builder.Property(b => b.NumberOfSeats)
            .IsRequired()
            .HasDefaultValue(1)
            .HasColumnName("NumberOfSeats")
            .HasColumnType("INTEGER");

        builder.Property(b => b.Notes)
            .HasMaxLength(1000)
            .HasColumnName("Notes")
            .HasColumnType("TEXT");

        // Audit properties
        builder.Property(b => b.CreatedAt)
            .IsRequired()
            .HasColumnName("CreatedAt")
            .HasColumnType("DATETIME2");

        builder.Property(b => b.UpdatedAt)
            .IsRequired()
            .HasColumnName("UpdatedAt")
            .HasColumnType("DATETIME2");

        builder.Property(b => b.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false)
            .HasColumnName("IsDeleted")
            .HasColumnType("INTEGER");

        builder.Property(b => b.DeletedAt)
            .HasColumnName("DeletedAt")
            .HasColumnType("DATETIME2");

        // Relationships
        builder.HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Event)
            .WithMany(e => e.Bookings)
            .HasForeignKey(b => b.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(b => b.UserId).HasDatabaseName("IX_Bookings_UserId");
        builder.HasIndex(b => b.EventId).HasDatabaseName("IX_Bookings_EventId");
        builder.HasIndex(b => b.Status).HasDatabaseName("IX_Bookings_Status");
        builder.HasIndex(b => b.IsDeleted).HasDatabaseName("IX_Bookings_IsDeleted");
        builder.HasIndex(b => new { b.UserId, b.EventId }).HasDatabaseName("IX_Bookings_UserEvent");

        // Query filters (soft delete)
        builder.HasQueryFilter(b => !b.IsDeleted);
    }
}
