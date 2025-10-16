using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.User.Core.Exceptions
{

    internal class UserInvalidPasswordException : CustomException
    {
        public UserInvalidPasswordException(string userId) : base($"Invalid password for user with ID: '{userId}'.",
            "Du har oppgitt feil password.")
        {
        }
    }
}