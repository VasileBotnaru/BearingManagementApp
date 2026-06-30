using BearingManagementApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BearingManagementApp.Infrastructure.Configurations;

/// <summary>
/// Fluent API configuration for Bearing entity.
/// </summary>
public class BearingConfiguration : IEntityTypeConfiguration<Bearing>
{
    public void Configure(EntityTypeBuilder<Bearing> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(b => b.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(b => b.Manufacturer)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(b => b.Size)
            .IsRequired(false);

        builder.Property(b => b.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(b => b.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Table configuration
        builder.ToTable("Bearings", "dbo");

        builder.HasIndex(b => b.Name)
            .HasDatabaseName("IX_Bearings_Name");

        builder.HasIndex(b => b.Type)
            .HasDatabaseName("IX_Bearings_Type");
    }
}
