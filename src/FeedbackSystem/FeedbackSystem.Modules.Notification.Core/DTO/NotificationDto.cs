namespace FeedbackSystem.Modules.Notification.Core.DTO;

public class NotificationDto
{
    public Guid Id { get; set; }
    public Guid ReferenceId { get; set; }
    public Guid NotifierId { get; set; }
    public Guid NotifiedId { get; set; }
    public string Type { get; set; }= null!;
    public bool IsRead { get; set; }
    
    public string Value { get; set; }= null!;
    
    public DateTime NotifiedAt { get; set; }
}