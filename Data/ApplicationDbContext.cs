using Auto_Scaling_Policy_Tester.Models;
using Microsoft.EntityFrameworkCore;

namespace Auto_Scaling_Policy_Tester.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ScalingRule> ScalingRules { get; set; }
        public DbSet<LoadTestResult> LoadTestResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LoadTestResult>()
                .HasOne(l => l.ScalingRule)
                .WithMany(r => r.LoadTestResults)
                .HasForeignKey(l => l.ScalingRuleId);
        }
    }
}