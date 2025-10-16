using FeedbackSystem.Modules.DevOps.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.TeamFoundation.WorkItemTracking.WebApi.Models;

namespace FeedbackSystem.Modules.DevOps.Core.DAL.EF.Contexts;

public class DevOpsDbContext : DbContext
{
    
    public DbSet<WorkItemObjectReference> WorkItemReferences { get; set; }
    
    public DevOpsDbContext(DbContextOptions<DevOpsDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("workitemreference");
        base.OnModelCreating(modelBuilder);
    }
}