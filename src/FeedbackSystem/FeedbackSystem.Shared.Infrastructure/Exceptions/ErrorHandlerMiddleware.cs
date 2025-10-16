using FeedbackSystem.Shared.Abstractions.Exceptions;
using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FeedbackSystem.Shared.Infrastructure.Exceptions
{
    /// <summary>
    /// Used for creating our own exceptions.
    /// </summary>
    public class ErrorHandlerMiddleware : IMiddleware
    {
        private readonly ILogger<ErrorHandlerMiddleware> _logger;

        public ErrorHandlerMiddleware(ILogger<ErrorHandlerMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception exception)
            {
                var statusCode = 500;
                var code = "error";
                var message = "There was an error";
                var display = "Det oppsto en ukjent feil";

                _logger.LogError(exception, exception.Message);
                if (exception is CustomException customException)
                {
                    statusCode = 400;
                    code = customException.GetType().Name.Underscore().Replace("_exception", string.Empty);
                    display = customException.Display;
                    message = customException.Message;
                }
                
                if (exception is FeedbackException feedbackException)
                {
                    statusCode = 400;
                    code = feedbackException.GetType().Name.Underscore().Replace("_exception", string.Empty);
                    display = feedbackException.Display;
                    message = feedbackException.Message;
                }

                if (exception is DomainException domainException)
                {
                    statusCode = 400;
                    code = domainException.GetType().Name.Underscore().Replace("_exception", string.Empty);
                    display = domainException.Display;
                    message = domainException.Message;
                }

                if (exception is CommentException commentException)
                {
                    statusCode = 400;
                    code = commentException.GetType().Name.Underscore().Replace("_exception", string.Empty);
                    display = commentException.Display;
                    message = commentException.Message;
                }
                

                context.Response.StatusCode = statusCode;
                await context.Response.WriteAsJsonAsync(new { code = code, display = display, message });
            }
        }
    }
}