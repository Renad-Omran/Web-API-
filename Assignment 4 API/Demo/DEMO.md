# Assignment 3 Demo: Middlewares, Action Filters, CORS

## Setup
1. Apply these files on top of Assignment 2 and replace the matching files.
2. Run the app: `dotnet run --project WebApplication1`
3. Open `Demo/demo.http` in Visual Studio or VS Code (REST Client) and run the requests in order.
4. Replace `@baseUrl` with the HTTPS port from `Properties/launchSettings.json`.

## What to show (screenshots)
| # | Request | What it proves |
|---|---------|----------------|
| 1 | Paged GET | Middleware adds its headers to every response |
| 4 | `/api/Demo/slow` | `ActionTimingFilter` measures action duration (check the console log) |
| 5 | `/api/Demo/throw` | Exception is converted to a ProblemDetails response, not a crash |
| 6 | OPTIONS with allowed origin | CORS preflight returns `Access-Control-Allow-Origin` |
| 7 | OPTIONS with other origin | Browser would block it (no `Access-Control-Allow-Origin`) |
| 9 | `/api/Demo/no-cors` | `[DisableCors]` overrides the global policy |
| 10 | Categories without token | `[Authorize]` returns 401 |

## Notes
- CORS origins come from `appsettings.json` under `Cors:AllowedOrigins`. Restart the app after changing them.
- `RateLimitingMiddleware` is still disabled. Its implementation uses static counters shared by all users and returns a 200 response with "Rate Limit Exceeded!", so it needs a rewrite before it is used.
- Remove `Controllers/DemoController.cs` before final submission if the assignment does not require demo endpoints.
