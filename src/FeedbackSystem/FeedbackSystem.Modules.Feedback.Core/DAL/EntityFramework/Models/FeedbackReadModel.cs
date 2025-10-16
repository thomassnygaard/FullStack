using System.Collections.ObjectModel;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;
using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Modules.Feedback.Core.Queries;

namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;

public class FeedbackReadModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; }= null!;
    public string Text { get; set; }= null!;
    public bool Published { get; set; }
    public string Category { get; set; } = null!;
    public int TotalLikes { get; set; }
    public string Type { get; set; }= null!;
    public string Status { get; set; }= null!;
    public DateTime CreatedAt { get; set; }
    public DateTime EditedAt { get; set; }
    public DateTime PingedAt { get; set; }
    
    public ICollection<FeedbackUpdateReadModel> UpdateItems { get; set; }
    public int Version { get; set; }
}