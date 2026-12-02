using System.Data;
using WebApplication1.Errors;

namespace WebApplication1.Middlewares
{
    public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment enviroment)
    {
        // Middleware is the braod exception boundary: place it before the rest of the pipeline to catch failures from MVC, other middleware, and non-MVC endpoints.

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                {
                    logger.LogError(ex,
                        "Request {TraceId} failed after the response started; the response cannot be replaced",
                        context.TraceIdentifier);
                    throw;
                }

                logger.LogError(ex,
                    "Unhandled exception while the processing request {TraceId}",
                    context.TraceIdentifier);

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.Headers["X-Request-Id"] = context.TraceIdentifier;

                var problem = ExceptionProblemDetailsFactory.Create(ex, context, enviroment);

                await context.Response.WriteAsJsonAsync(
                    problem,
                    options: null,
                    contentType: "application/problem+json",
                    cancellationToken: context.RequestAborted
                    );
            }
        }
    }
}
