# QuickBite

**Live demo:** https://ziadhanii.github.io/quickbite-vue-dotnet/

A full-stack food ordering app: a Vue 3 single-page front end on top of an ASP.NET Core Web API.

## Features

- Browse the menu and open a dish
- Add items to a cart and place an order
- Register and sign in with JWT access and refresh tokens, plus email confirmation and password reset
- Order history and order details for the signed-in customer
- Admin role can update order status
- Menu item management endpoints (create, update, delete, with image upload)

## Tech stack

**Backend** (`backend/QuickBite`) — .NET 10 Web API with controllers organised by feature: `Auth`, `MenuItems`, `Orders`. ASP.NET Core Identity with JWT bearer authentication and refresh tokens, EF Core with SQL Server and migrations, FluentValidation, Mapster, Swagger/OpenAPI with the Scalar UI, and HTML email templates.

**Frontend** (`frontend`) — Vue 3 with Vite, Vue Router, Pinia, Axios, Bootstrap 5 and SweetAlert2.

## Running locally

Backend:

```bash
cd backend/QuickBite
# set ConnectionStrings:DefaultConnection and JwtSettings in appsettings.json
dotnet ef database update
dotnet run
```

Frontend:

```bash
cd frontend
npm install
npm run dev
```

## Screenshots

| Home page |
|:--:|
| <img src="docs/screenshots/home-page.png" alt="Home, Orders and Admin in the navbar, with the cart badge and account links." width="420"> |
