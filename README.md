# Assignment 2 API

Apply these files on top of Assignment 1 (the repo already contains the Assignment 1 code).

## Files
- Helper: `CustomerProfile.cs`, `OrderProfile.cs` (AutoMapper), `PaginationExtensions.cs`
- Services: `ICustomerService` / `CustomerService`, `IOrderService` / `OrderService`, `IOrderDetailService` / `OrderDetailService`
- Controllers: `CustomersController.cs`, `OrdersController.cs`, `OrderDetailsController.cs` (replace the Assignment 1 versions)
- Data: `StoreContextSeeding.cs` (replace), `Seeding/Customers.json`, `Seeding/Orders.json` (new)

## Manual edits to existing files
1. `Program.cs`: change the seeding call to
   `await StoreContextSeeding.SeedAsync(dbContext, app.Environment.ContentRootPath);`
2. `Extensions/ApplicationServiceExtension.cs`:
   - Session 02 block, add inside `AddAutoMapper`:
     `cfg.AddProfile<CustomerProfile>();` and `cfg.AddProfile<OrderProfile>();`
   - Session 03 block, add:
     `services.AddScoped<ICustomerService, CustomerService>();`
     `services.AddScoped<IOrderService, OrderService>();`
     `services.AddScoped<IOrderDetailService, OrderDetailService>();`

## Endpoints
- `GET /api/Customers?pageNumber=1&pageSize=10&searchTerm=ahmed`
- `GET /api/Orders?pageNumber=1&pageSize=10&searchTerm=ahmed&customerId=1&fromDate=2026-11-01&toDate=2026-11-30`
- `GET /api/OrderDetails?pageNumber=1&pageSize=10&orderId=1&productId=2`
- All CRUD endpoints return `GenericResult<T>` (`IsSuccess`, `Value`, `Error`).
