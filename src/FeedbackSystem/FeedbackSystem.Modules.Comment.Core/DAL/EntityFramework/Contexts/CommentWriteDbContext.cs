using FeedbackSystem.Modules.Comment.Core.DAL.EF.Config;
using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;

public class CommentWriteDbContext : DbContext
{
    public DbSet<CommentEntity> Comments { get; set; }

    //  dotnet ef migrations add Comment_Write_Model_init --startup-project ../FeedbackSystem.Api -o ./DAL/EF/Migrations --context CommentWriteDbContext

    public CommentWriteDbContext(DbContextOptions<CommentWriteDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("comment");
        base.OnModelCreating(modelBuilder);

        var configuration = new CommentWriteConfiguration();
        modelBuilder.ApplyConfiguration<CommentEntity>(configuration);
    }
}