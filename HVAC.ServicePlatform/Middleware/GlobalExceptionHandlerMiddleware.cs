using System.Net;
using System.Text.Json;

namespace HVAC.ServicePlatform.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError;
            var message = "An error occurred while processing your request.";

            // Handle specific exception types
            switch (exception)
            {
                case ArgumentException argEx:
                    code = HttpStatusCode.BadRequest;
                    message = argEx.Message;
                    break;
                case KeyNotFoundException keyEx:
                    code = HttpStatusCode.NotFound;
                    message = keyEx.Message;
                    break;
                case UnauthorizedAccessException:
                    code = HttpStatusCode.Unauthorized;
                    message = "You are not authorized to perform this action.";
                    break;
                case InvalidOperationException invalidOpEx:
                    code = HttpStatusCode.BadRequest;
                    message = invalidOpEx.Message;
                    break;
            }

            // Generic Exception messages (from service layer)
            if (exception.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                code = HttpStatusCode.NotFound;
                message = exception.Message;
            }
            else if (exception.Message.Contains("not authorized", StringComparison.OrdinalIgnoreCase) ||
                     exception.Message.Contains("forbidden", StringComparison.OrdinalIgnoreCase))
            {
                code = HttpStatusCode.Forbidden;
                message = exception.Message;
            }
            else if (exception.Message.Contains("invalid", StringComparison.OrdinalIgnoreCase) ||
                     exception.Message.Contains("cannot", StringComparison.OrdinalIgnoreCase))
            {
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
            }

            var result = JsonSerializer.Serialize(new
            {
                error = message,
                statusCode = (int)code
            });

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            return context.Response.WriteAsync(result);
        }
    }
}
