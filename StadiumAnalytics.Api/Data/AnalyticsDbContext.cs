using Microsoft.EntityFrameworkCore;
using StadiumAnalytics.Api.Models;

namespace StadiumAnalytics.Api.Data
{
    public class AnalyticsDbContext : DbContext
    {
        public DbSet<GateActivity> GateActivities { get; set; } = null!;

        public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options)
            : base(options)
        {
        }
    }
}