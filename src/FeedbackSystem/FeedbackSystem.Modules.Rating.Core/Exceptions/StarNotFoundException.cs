using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Rating.Core.Exceptions;

public class StarNotFoundException : CustomException
{
    public StarNotFoundException(Guid Id) : base($"Star not found:{Id}", "Vurdering ikke funnet")
    {
    }
}