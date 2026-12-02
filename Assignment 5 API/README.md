# Assignment 5 API: Authentication and Authorization

Apply these files on top of Assignment 3 (Assignment 4 is not part of this folder). Replace every file with the same path.

## What this session covers
- ASP.NET Core Identity with `ApplicationUser` and `IdentityRole`
- Registration and login (`/api/Account/register`, `/api/Account/login`)
- JWT tokens that carry the user's email and roles as claims
- `[Authorize]` for logged-in users and `[Authorize(Roles = "Admin")]` for admin-only actions
- Seeding roles (`Admin`, `User`) and a default admin account on startup
- Account lockout after repeated wrong passwords (Identity default policy)

## Authorization rules
| Endpoint | Anonymous | User | Admin |
|---|---|---|---|
| Account register / login | yes | yes | yes |
| Customers, Orders, OrderDetails, Categories: read and create/update | no | yes | yes |
| Customers, Orders, OrderDetails: delete | no | no (403) | yes |
| Categories: create, update, delete | no | no (403) | yes |

## Files
- `Program.cs` (replace): seeds Identity roles and admin, adds the auth middleware in the correct order
- `appsettings.json` (replace): adds the `Seed` section for the admin account
- `Services/IJwtService.cs`, `Services/JwtService.cs` (replace): token now includes role claims
- `Dtos/AccountDtos/RegisterUserRequest.cs` (new): registration includes `FullName`
- `Data/IdentitySeeding.cs` (new): role and admin seeding, role name constants
- `Controllers/AccountController.cs` (replace): register, login, me
- `Controllers/CustomersController.cs`, `OrdersController.cs`, `OrderDetailsController.cs`, `CategoriesController.cs` (replace): `[Authorize]` and role rules
- `Controllers/DemoController.cs` (replace): adds `secure` and `admin-only` demo endpoints
- `Demo/auth-demo.http`: requests in order

## Manual steps
1. Copy the files into the project. No new migration is needed, because the `AspNetUsers` table already has `FullName` (it comes from the `AddIdentity` migration).
2. Build: `dotnet build WebApplication1.slnx`
3. Run the app once. It creates the roles and the admin account (`admin@example.com` / `Admin@123`). If you change the password in `appsettings.json`, delete the admin row first, because the seeder skips existing users.
4. Open `Demo/auth-demo.http`, set `@baseUrl`, and run the requests in order.

## Known limits
- Swagger has no "Authorize" button in this version. Use the `.http` file (or Postman) and send the header `Authorization: Bearer <token>`.
- Tokens expire after `Jwt:DurationInMinutes` (60). Refresh tokens are not implemented.
- `RateLimitingMiddleware` is still disabled (see Assignment 3).
