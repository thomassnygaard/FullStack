using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.User.Core.Exceptions
{

    internal class UserDoesNotExistException : CustomException
    {
        public UserDoesNotExistException(string userId) : base($"User with ID: '{userId}' does not exist.",
            "Brukeren finnes ikke.")
        {
        }
    }
}