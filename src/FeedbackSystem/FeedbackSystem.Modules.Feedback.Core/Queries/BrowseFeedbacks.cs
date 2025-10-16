using FeedbackSystem.Modules.Feedback.Core.DTO;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Modules.Feedback.Core.Queries;

public class BrowseFeedbacks : QueryPaged<FeedbackDto>
{
    public string? Type { get; set; }
    public bool showPrivate { get; set; } = false;
    public string? Status { get; set; }
    public Guid? CategoryId { get; set; }
    public string? SortBy { get; set; }
    public Guid? UserId { get; set; }
}