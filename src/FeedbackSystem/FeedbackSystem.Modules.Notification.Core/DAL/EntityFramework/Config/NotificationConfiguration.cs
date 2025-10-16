using AutoMapper.Execution;
using FeedbackSystem.Modules.Notification.Core.Domain.Entities;
using FeedbackSystem.Modules.Notification.Core.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FeedbackSystem.Modules.Notification.Core.DAL.EF.Config;

public class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.HasKey(x => x.Id);

        var typeConverter =
            new ValueConverter<NotificationType, string>(x => x.ToString(), y => new NotificationType(y));

        builder.Property(x => x.Type)
            .HasConversion(typeConverter);
    }
}