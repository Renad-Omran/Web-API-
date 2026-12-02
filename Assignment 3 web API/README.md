# DEPI Web API Project (Assignments 1, 2 & 3 Combined)

This repository contains the complete ASP.NET Core Web API solution integrating **Assignment 1**, **Assignment 2**, and **Assignment 3** architectural patterns.

## Implemented Patterns & Features
1. **EF Core Interceptors (`Data/Interceptors/`)**:
   - `CreatedAtInterceptor`: Automatically sets `CreatedAt` and `ModifiedAt` on entity insertion.
   - `ModifiedAtInterceptor`: Automatically updates `ModifiedAt` on entity updates.
   - `SoftDeleteInterceptor`: Intercepts `Deleted` states on `BaseEntity` subclasses (`Customer`, `Order`, `Category`, `Product`) and converts them into soft deletes (`IsDeleted = true`).
2. **IServiceCollection Extension (`Extensions/ApplicationServiceExtension.cs`)**:
   - Centralizes Dependency Injection registration for `ApplicationDbContext` + Interceptors, AutoMapper Profiles (`CustomerProfile`, `OrderProfile`, `CategoryProfile`, `ProductProfile`), Repositories, Services, Middlewares, Filters, CORS, and JWT Identity Authentication.
3. **Generic Repository & Specific Repository Design Patterns (`Repositories/`)**:
   - `IGenericRepositroy<T>` / `GenericRepository<T>` for common CRUD & `IQueryable<T>` operations on `BaseEntity` entities.
   - Dedicated repositories: `ICustomerRepository` / `CustomerRepository`, `IOrderRepository` / `OrderRepository`, `IOrderDetailRepository` / `OrderDetailRepository`, and `ICategoryRepository` / `CategoryRepository`.
4. **Service Design Pattern (`Services/`)**:
   - Business logic encapsulated cleanly in `CustomerService`, `OrderService`, `OrderDetailService`, and `CategoryService` returning `GenericResult<T>` / `Result` with pagination (`PaginatedList<T>`).

## Database Migration & Run
Before running, generate a migration for the newly added entities (`Customer`, `Order`, `OrderDetail`) if needed:
```bash
dotnet ef migrations add AddCustomersAndOrders --project WebApplication1
dotnet run --project WebApplication1
```
