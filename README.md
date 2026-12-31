# QuickBite

**Live demo:** https://ziadhanii.github.io/quickbite-vue-dotnet/
**Live API:** https://quickbite-api-drab.vercel.app/swagger — Swagger UI with every endpoint, grouped by feature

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

## Run it with Docker

The whole stack - SQL Server, the .NET API and the Vue client - comes up with one command:

```bash
docker compose up --build
```

- Web client: http://localhost:5173
- API and Swagger UI: http://localhost:8080/swagger
- SQL Server: localhost:1433 (the `sa` password comes from `SQL_PASSWORD`, default `QuickBite!Pass123`)

The API waits for the database health check, then applies its EF Core migrations and seeds the admin user, so the first start on an empty database is all that is needed. Data lives in the `sqldata` volume and survives `docker compose down`.

Images can also be built on their own:

```bash
docker build -t quickbite-api ./backend
docker build -t quickbite-web ./frontend
```

`backend/Dockerfile` is a two-stage .NET 10 build that listens on `$PORT` when the host provides one (that is how the live API runs on Vercel) and on 8080 otherwise. `frontend/Dockerfile` builds the Vite bundle and serves it from nginx with SPA fallback; the API URL is passed in as the `VITE_API_URL` build argument.

The same two images are built and smoke-tested on every push by `.github/workflows/docker.yml`: it starts the compose stack, waits for the API, then checks `/swagger`, the OpenAPI document, `/api/menuitem` and the web client, and prints the container logs.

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
