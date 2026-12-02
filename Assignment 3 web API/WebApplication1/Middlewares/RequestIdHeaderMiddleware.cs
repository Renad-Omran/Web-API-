namespace WebApplication1.Middlewares
{
    /// <summary>
    /// Middleware that assigns HttpContext.TraceIdentifier to the X-Request-Id response header and logs the assignment.
    /// </summary>
    /// <remarks>Adds the X-Request-Id response header for each request and then invokes the next middleware
    /// in the pipeline.</remarks>
    /// <param name="logger">Logger used to write debug-level messages when assigning the request identifier, including the HTTP method and
    /// request path.</param>
    public sealed class RequestIdHeaderMiddleware(ILogger<RequestIdHeaderMiddleware> logger) : IMiddleware
    {

        // IMiddleware is activated through DI for each request, so it can safely receive scoped services.
        // Choose this style when middleware need request-scoped dependencies or an explicit DI-Managed lifetime.
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var requestId = context.TraceIdentifier;
            context.Response.Headers["X-Request-Id"] = requestId;

            logger.LogDebug(
                "Assigned request ID {RequestId} to {Method} {Path}",
                requestId,
                context.Request.Method,
                context.Request.Path
                );

            await next(context);
        }
    }
}
