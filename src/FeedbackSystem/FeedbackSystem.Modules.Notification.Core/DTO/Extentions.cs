using FeedbackSystem.Modules.Notification.Core.Domain.Entities;

namespace FeedbackSystem.Modules.Notification.Core.DTO;

internal static class Extentions
{
public static NotificationDto AsDto(this NotificationEntity notificationEntity)
{
    var Dto = new NotificationDto()
    {
        Id = notificationEntity.Id,
        ReferenceId = notificationEntity.ReferenceId,
        NotifierId = notificationEntity.NotifierId,
        NotifiedId = notificationEntity.NotifiedId,
        Type = notificationEntity.Type.ToString(),
        NotifiedAt = notificationEntity.NotifiedAt,
        Value = notificationEntity.Value
    }; return Dto;
}
}