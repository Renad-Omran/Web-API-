using System.Diagnostics;

namespace WebApplication1.Middlewares
{
    /// <summary>
    /// Measures HTTP request processing time and logs elapsed duration and failures.
    /// </summary>
    /// <remarks>Logs an information message with HTTP method, path, status code and elapsed milliseconds on
    /// successful completion; logs an error with the exception and elapsed milliseconds when the request
    /// throws.</remarks>
    /// <param name="next">Delegate that invokes the next middleware in the pipeline.</param>
    /// <param name="logger">Logger used to record request durations and exceptions.</param>
    public sealed class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        // Conventional middleware is contructed with the next RequestDelegate and exposes InvokeAsync.
        // use this style for resable pipeline behavior; middleware instances are long-lived, so contructor dependencies should be safe for that lifetime(for example, logger, not a scoped DbContext
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception? failure = null;

            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                failure = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();

                if (failure is null)
                {
                    logger.LogInformation(
                        "HTTP {Method} {Path} returned {StatusCode} in {ElapsedMillisconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        context.Response.StatusCode,
                        stopwatch.Elapsed.TotalMilliseconds);
                }
                else
                {
                    logger.LogError(
                        failure,
                        "HTTP {Method} {Path} failed after {ElapsedMilliseconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        stopwatch.Elapsed.TotalMilliseconds
                        );
                }
            }
        }

    }
}
