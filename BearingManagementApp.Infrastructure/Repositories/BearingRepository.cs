using BearingManagementApp.Domain.Entities;
using BearingManagementApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BearingManagementApp.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Bearing aggregate.
/// </summary>
public class BearingRepository(DbContext context) : Repository<Bearing>(context), IBearingRepository
{
}
