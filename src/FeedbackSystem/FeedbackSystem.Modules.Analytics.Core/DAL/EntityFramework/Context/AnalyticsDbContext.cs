using FeedbackSystem.Modules.Analytics.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Analytics.Core.DAL.EF.Context;

public sealed class AnalyticsDbContext : DbContext
{
    public DbSet<AnalyticsEntity> Analytics { get; set; }

    //  dotnet ef migrations add Analytics_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context AnalyticsDbContext

    
    public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("analytics");
        base.OnModelCreating(modelBuilder);
    }
}