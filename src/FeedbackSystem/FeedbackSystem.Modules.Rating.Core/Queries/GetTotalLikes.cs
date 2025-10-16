using FeedbackSystem.Modules.Rating.Core.DTO;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Modules.Rating.Core.Queries;

public class GetTotalLikes : IQuery<TotalLikesDto>
{
   public Guid ReferenceId { get; set; }
   
   
}