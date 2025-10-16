using AutoMapper.Execution;
using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Config;

internal sealed class FeedbackWriteConfiguration : IEntityTypeConfiguration<FeedbackEntity>, IEntityTypeConfiguration<FeedbackUpdateItem>
{
    public void Configure(EntityTypeBuilder<FeedbackEntity> builder)
    {
        // Primary Key
        builder.HasKey(pl => pl.Id);

        // Converters
        var feedbackUserIdConverter = new ValueConverter<FeedbackUserId, string>(s => s.Value.ToString(),
            s => new FeedbackUserId(Guid.Parse(s)));
        var statusConverter = new ValueConverter<StatusType, string>(s => s.ToString(),
            s => StatusType.Create(s));
        var categoryConverter = new ValueConverter<CategoryType, string>(s => s.ToString(),
            s => CategoryType.Create(s));
        var titleConverter = new ValueConverter<FeedbackTitle, string>(t => t.Value, t => new FeedbackTitle(t));
        var textConverter = new ValueConverter<FeedbackText, string>(t => t.Value, t => new FeedbackText(t));

        var typeConverter = new ValueConverter<FeedbackType, string>(t => t.Value.ToString(),
            t => new FeedbackType(t));

        // Builders
        builder
            .Property(f => f.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, id => new FeedbackId(id));
        

        builder
            .Property(f => f.UserId)
            .HasConversion(feedbackUserIdConverter);

        builder
            .Property(typeof(StatusType), "_status")
            .HasConversion(statusConverter)
            .HasColumnName("Status");

        builder
            .Property(typeof(FeedbackTitle), "_title")
            .HasConversion(titleConverter)
            .HasColumnName("Title");

        builder
            .Property(typeof(FeedbackText), "_text")
            .HasConversion(textConverter)
            .HasColumnName("Text");

        builder
            .Property(typeof(FeedbackType), "_type")
            .HasConversion(typeConverter)
            .HasColumnName("Type");

        builder
            .Property(typeof(CategoryType), "_category")
            .HasConversion(categoryConverter)
            .HasColumnName("Category");

        builder
            .Property(typeof(int), "_totalLikes")
            .HasColumnName("TotalLikes");

        builder
            .HasMany(typeof(FeedbackUpdateItem), "_updateItems")
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        // Table name:
        builder.ToTable("Feedbacks");
    }

    public void Configure(EntityTypeBuilder<FeedbackUpdateItem> builder)
    {
        builder.Property<Guid>("Id");
        builder.Property(u => u.UserId);
        builder.Property(u => u.Title);
        builder.Property(u => u.Text);
        builder.Property(u => u.AtCreated);
        builder.ToTable("FeedbackUpdates");
    }
}