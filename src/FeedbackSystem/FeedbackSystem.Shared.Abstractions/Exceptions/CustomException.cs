namespace FeedbackSystem.Shared.Abstractions.Exceptions
{

    public class CustomException : Exception
    {
        // This is a readable error message for frontend.
        public string Display { get; }

        protected CustomException(string message, string display) : base(message)
        {
            Display = display;
        }
    }
}