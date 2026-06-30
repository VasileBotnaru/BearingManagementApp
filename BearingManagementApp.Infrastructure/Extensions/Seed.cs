using BearingManagementApp.Domain.Entities;
using BearingManagementApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BearingManagementApp.Infrastructure.Extensions
{
    public static class Seed
    {
        public static void GenerateSeed(this ModelBuilder modelBuilder)
        {
            var bearings = new[]
            {
                Bearing.Create(new Guid("24ce4f64-9a37-4c47-aa15-aef76bdf3be2"), "Item 1", BearingType.BallBearing, "LTU", 10.5, new DateTime(2026, 6, 29, 10, 26, 30, 528, DateTimeKind.Utc), new DateTime(2026, 6, 29, 11, 26, 30, 528, DateTimeKind.Utc)),
                Bearing.Create(new Guid("6eb8a7f3-b502-4608-8d40-b253312ba7ba"), "Item 2", BearingType.RollerBearing, "NDL", 25.0, new DateTime(2026, 6, 29, 10, 26, 30, 527, DateTimeKind.Utc), new DateTime(2026, 6, 29, 10, 26, 30, 527, DateTimeKind.Utc)),
                Bearing.Create(new Guid("9d2e95db-5038-4b3e-a099-0a20526fef28"), "Item 3", BearingType.TaperedBearing, "VPJ", 35.0, new DateTime(2026, 6, 29, 10, 26, 30, 528, DateTimeKind.Utc), new DateTime(2026, 6, 29, 10, 26, 30, 528, DateTimeKind.Utc))
            };
            foreach (var bearing in bearings)
            {
                modelBuilder.Entity<Bearing>().HasData(bearing);
            }
        }
    }
}
