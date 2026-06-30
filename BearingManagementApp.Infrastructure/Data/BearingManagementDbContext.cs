using BearingManagementApp.Domain.Entities;
using BearingManagementApp.Infrastructure.Configurations;
using BearingManagementApp.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BearingManagementApp.Infrastructure.Data;

/// <summary>
/// BearingManagement DbContext for SQL Server.
/// Configures entity mappings and database schema.
/// </summary>
public class BearingManagementDbContext(DbContextOptions<BearingManagementDbContext> options) : DbContext(options)
{
    public DbSet<Bearing> Bearings => Set<Bearing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new BearingConfiguration());
        modelBuilder.GenerateSeed();
    }
}
