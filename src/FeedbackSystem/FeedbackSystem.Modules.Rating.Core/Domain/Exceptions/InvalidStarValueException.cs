using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Rating.Core.Domain.Exceptions;

public class InvalidStarValueException : DomainException
{
    public InvalidStarValueException() : base("Invalid star value! Value has to be between 1 and 5.", "Ugyldig stjerne verdi.")
    {
    }
}