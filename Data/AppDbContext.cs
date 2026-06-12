using Microsoft.EntityFrameworkCore;
using KickMulti.Models;

namespace KickMulti.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ScheduleEntry> Schedules => Set<ScheduleEntry>();

        public DbSet<User> Users => Set<User>();

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                "Host=aws-1-us-west-1.pooler.supabase.com;" +
                "Port=5432;" +
                "Database=postgres;" +
                "Username=postgres.xgmcvmpgvsaelblvincx;" +
                "Password=multikick2026;" +
                "SSL Mode=Require;" +
                "Trust Server Certificate=true;");
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
        }
    }
}