using FeedbackSystem.Modules.Notification.Core.Domain.ValueObjects;
using FeedbackSystem.Shared.Abstractions.Domain;

namespace FeedbackSystem.Modules.Notification.Core.Domain.Entities;

public class NotificationEntity : AggregateRoot<Guid>
{
    public Guid Id { get; set; }
    public Guid ReferenceId { get; set; }
    public Guid NotifierId { get; set; }
    public Guid NotifiedId { get; set; }

    public NotificationType Type;
    
    public string Value { get; set; }
    
    public DateTime NotifiedAt { get; set; }
    
    public NotificationEntity(Guid id, Guid referenceId, Guid notifierId, Guid notifiedId, NotificationType type, string value)
    {
        Id = id;
        ReferenceId = referenceId;
        NotifierId = notifierId;
        NotifiedId = notifiedId;
        Type = type;
        Value = value;
        NotifiedAt = DateTime.UtcNow;
        

    }
    private NotificationEntity()
    {}
}