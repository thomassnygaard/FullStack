using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Rating.Core.Exceptions;

public class RatingNotFoundException : CustomException
{
    public RatingNotFoundException(Guid Id) : base($"Rating not found:{Id}", "Vurdering ikke funnet")
    {
    }
}