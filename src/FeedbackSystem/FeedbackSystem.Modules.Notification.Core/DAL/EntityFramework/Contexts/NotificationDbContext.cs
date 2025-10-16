using FeedbackSystem.Modules.Notification.Core.DAL.EF.Config;
using FeedbackSystem.Modules.Notification.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Notification.Core.DAL.EF.Contexts;

public class NotificationDbContext : DbContext
{
    public DbSet<NotificationEntity> Notifications { get; set; }

    //  dotnet ef migrations add Notification_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context NotificationDbContext

    
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("notification");
        base.OnModelCreating(modelBuilder);
        
        var configuration = new NotificationConfiguration();
        modelBuilder.ApplyConfiguration<NotificationEntity>(configuration);
    }
}